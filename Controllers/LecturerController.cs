using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CMCS.Models;
using CMCS.Data;
using System.Globalization;

namespace CMCS.Controllers
{
    public class LecturerController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public LecturerController(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public IActionResult Index()
        {
            var lecturerId = 1;
            var claims = _context.Claims
                .Include(c => c.ClaimItems)
                .Include(c => c.SupportingDocuments)
                .Where(c => c.LecturerUserId == lecturerId)
                .OrderByDescending(c => c.DateSubmitted)
                .ToList();

            return View(claims);
        }

        [HttpGet]
        public IActionResult Create()
        {
            var claim = new Claim
            {
                ClaimItems = new List<ClaimItem>
        {
            new ClaimItem() // This ensures at least one item exists
        }
            };
            return View(claim);
        }


        [HttpPost]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(IFormCollection form, List<IFormFile> files)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("=== STARTING CLAIM SUBMISSION ===");

                // Extract basic info
                var month = form["Month"].ToString();
                var year = form["Year"].ToString();

                System.Diagnostics.Debug.WriteLine($"BASIC INFO - Month: '{month}', Year: '{year}'");

                // Create the claim
                var claim = new Claim
                {
                    Month = month,
                    Year = int.Parse(year),
                    LecturerUserId = 1,
                    Status = "Submitted",
                    DateSubmitted = DateTime.Now,
                    ClaimItems = new List<ClaimItem>()
                };

                // Look for ClaimItems by checking indexes 0-5
                int validItems = 0;
                for (int i = 0; i < 5; i++)
                {
                    var moduleKey = $"ClaimItems[{i}].ModuleCode";

                    if (form.ContainsKey(moduleKey))
                    {
                        var moduleValue = form[moduleKey].ToString();
                        var dateValue = form[$"ClaimItems[{i}].DateOfWork"].ToString();
                        var descValue = form[$"ClaimItems[{i}].Description"].ToString();
                        var hoursValue = form[$"ClaimItems[{i}].HoursWorked"].ToString();
                        var rateValue = form[$"ClaimItems[{i}].HourlyRate"].ToString();

                        System.Diagnostics.Debug.WriteLine($"ITEM {i}:");
                        System.Diagnostics.Debug.WriteLine($"  Module: '{moduleValue}'");
                        System.Diagnostics.Debug.WriteLine($"  Date: '{dateValue}'");
                        System.Diagnostics.Debug.WriteLine($"  Desc: '{descValue}'");
                        System.Diagnostics.Debug.WriteLine($"  Hours: '{hoursValue}'");
                        System.Diagnostics.Debug.WriteLine($"  Rate: '{rateValue}'");

                        // Check if this item has data
                        if (!string.IsNullOrWhiteSpace(moduleValue) &&
                            !string.IsNullOrWhiteSpace(descValue) &&
                            !string.IsNullOrWhiteSpace(hoursValue) &&
                            !string.IsNullOrWhiteSpace(rateValue) &&
                            !string.IsNullOrWhiteSpace(dateValue))
                        {
                            // FIXED: Better decimal parsing that handles both comma and period
                            decimal hours = ParseDecimal(hoursValue);
                            decimal rate = ParseDecimal(rateValue);

                            System.Diagnostics.Debug.WriteLine($"  PARSED - Hours: {hours}, Rate: {rate}");

                            if (hours > 0 && rate > 0 && DateTime.TryParse(dateValue, out DateTime date))
                            {
                                var claimItem = new ClaimItem
                                {
                                    ModuleCode = moduleValue,
                                    Description = descValue,
                                    HoursWorked = hours,
                                    HourlyRate = rate,
                                    DateOfWork = date
                                };

                                claim.ClaimItems.Add(claimItem);
                                validItems++;
                                System.Diagnostics.Debug.WriteLine($"  ADDED ITEM {i}");
                            }
                            else
                            {
                                System.Diagnostics.Debug.WriteLine($"  SKIPPED ITEM {i} - Invalid numbers or date");
                            }
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine($"  SKIPPED ITEM {i} - Missing required fields");
                        }
                    }
                }

                System.Diagnostics.Debug.WriteLine($"=== PROCESSING COMPLETE ===");
                System.Diagnostics.Debug.WriteLine($"Valid items found: {validItems}");

                // Check if we have valid items
                if (validItems == 0)
                {
                    System.Diagnostics.Debug.WriteLine("FAILURE: No valid items found!");
                    ModelState.AddModelError("", "Please add at least one valid claim item with all fields completed.");
                    return View(new Claim { ClaimItems = new List<ClaimItem> { new ClaimItem() } });
                }

                // Calculate total
                claim.TotalAmount = claim.ClaimItems.Sum(i => i.LineTotal);
                System.Diagnostics.Debug.WriteLine($"TOTAL CALCULATED: R{claim.TotalAmount}");

                // Save to database
                _context.Claims.Add(claim);
                await _context.SaveChangesAsync();
                System.Diagnostics.Debug.WriteLine($"DATABASE SAVE SUCCESSFUL - Claim ID: {claim.ClaimId}");

                // Handle files
                if (files != null && files.Count > 0)
                {
                    await HandleFileUploads(files, claim.ClaimId);
                }

                TempData["SuccessMessage"] = $"Claim submitted successfully! {validItems} item(s) totaling R{claim.TotalAmount.ToString("N2")}";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CRITICAL ERROR: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"STACK TRACE: {ex.StackTrace}");
                ModelState.AddModelError("", $"System error: {ex.Message}");
            }

            return View(new Claim { ClaimItems = new List<ClaimItem> { new ClaimItem() } });
        }

        // FIXED: Add helper method to handle decimal parsing with both comma and period
        private decimal ParseDecimal(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return 0;

            // Try parsing with current culture
            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.CurrentCulture, out decimal result))
                return result;

            // Try parsing with invariant culture (period as decimal separator)
            if (decimal.TryParse(value, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
                return result;

            // Try replacing comma with period and vice versa
            var alternativeValue = value.Contains(',') ? value.Replace(',', '.') : value.Replace('.', ',');
            if (decimal.TryParse(alternativeValue, NumberStyles.Any, CultureInfo.InvariantCulture, out result))
                return result;

            return 0;
        }



        private async Task HandleFileUploads(List<IFormFile> files, int claimId)
        {
            foreach (var file in files)
            {
                if (file != null && file.Length > 0)
                {
                    try
                    {
                        var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads");
                        if (!Directory.Exists(uploadsPath))
                            Directory.CreateDirectory(uploadsPath);

                        var secureFileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                        var filePath = Path.Combine(uploadsPath, secureFileName);

                        using (var fileStream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(fileStream);
                        }

                        var document = new SupportingDocument
                        {
                            ClaimId = claimId,
                            OriginalFileName = file.FileName,
                            StoredFileName = secureFileName,
                            FileType = file.ContentType,
                            UploadDate = DateTime.Now
                        };

                        _context.SupportingDocuments.Add(document);
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine($"File error: {ex.Message}");
                    }
                }
            }
            await _context.SaveChangesAsync();
        }

        public IActionResult DownloadFile(int documentId)
        {
            var document = _context.SupportingDocuments
                .Include(d => d.Claim)
                .FirstOrDefault(d => d.DocumentId == documentId && d.Claim.LecturerUserId == 1);

            if (document == null) return NotFound();

            var filePath = Path.Combine(_environment.WebRootPath, "uploads", document.StoredFileName);
            if (!System.IO.File.Exists(filePath)) return NotFound();

            var fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "application/octet-stream", document.OriginalFileName);
        }

        public IActionResult Details(int id)
        {
            var claim = _context.Claims
                .Include(c => c.ClaimItems)
                .Include(c => c.SupportingDocuments)
                .FirstOrDefault(c => c.ClaimId == id && c.LecturerUserId == 1);

            return claim == null ? NotFound() : View(claim);
        }
    }
}