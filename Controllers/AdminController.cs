using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CMCS.Models;
using CMCS.Data;

namespace CMCS.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Dashboard()
        {
            var stats = new
            {
                TotalClaims = _context.Claims.Count(),
                PendingClaims = _context.Claims.Count(c => c.Status == "Submitted"),
                ApprovedClaims = _context.Claims.Count(c => c.Status == "ApprovedByManager"),
                TotalLecturers = _context.Users.Count(u => u.Role == "Lecturer")
            };

            ViewData["Stats"] = stats;
            return View(); // Make sure this returns View()
        }

        public IActionResult Reports()
        {
            var approvedClaims = _context.Claims
                .Include(c => c.Lecturer)
                .Include(c => c.ProcessedByCoordinator)
                .Include(c => c.ProcessedByManager)
                .Where(c => c.Status == "ApprovedByManager")
                .OrderByDescending(c => c.DateProcessed)
                .ToList();

            return View(approvedClaims); // Make sure this returns View with model
        }

        public IActionResult ManageUsers()
        {
            var users = _context.Users.OrderBy(u => u.Role).ThenBy(u => u.LastName).ToList();
            return View(users); // Make sure this returns View with model
        }

        public IActionResult GenerateMonthlyReport(int month, int year)
        {
            var claims = _context.Claims
                .Include(c => c.Lecturer)
                .Include(c => c.ClaimItems)
                .Where(c => c.Month == GetMonthName(month) && c.Year == year && c.Status == "ApprovedByManager")
                .ToList();

            var reportData = new
            {
                Month = GetMonthName(month),
                Year = year,
                TotalClaims = claims.Count,
                TotalAmount = claims.Sum(c => c.TotalAmount),
                Claims = claims.Select(c => new
                {
                    c.ClaimId,
                    Lecturer = $"{c.Lecturer?.FirstName} {c.Lecturer?.LastName}",
                    c.TotalAmount,
                    c.DateProcessed
                })
            };

            // In real implementation, generate PDF/Excel report
            TempData["SuccessMessage"] = $"Monthly report generated for {GetMonthName(month)} {year}";
            return RedirectToAction("Reports");
        }

        
       

        [HttpPost]
        public IActionResult UpdateUser(int userId, string firstName, string lastName, string email, string role)
        {
            var user = _context.Users.Find(userId);
            if (user != null)
            {
                user.FirstName = firstName;
                user.LastName = lastName;
                user.Email = email;
                user.Role = role;

                _context.SaveChanges();
                TempData["SuccessMessage"] = "User updated successfully";
            }

            return RedirectToAction("ManageUsers");
        }

        private string GetMonthName(int month)
        {
            return month switch
            {
                1 => "January",
                2 => "February",
                3 => "March",
                4 => "April",
                5 => "May",
                6 => "June",
                7 => "July",
                8 => "August",
                9 => "September",
                10 => "October",
                11 => "November",
                12 => "December",
                _ => "Unknown"
            };
        }
    }
}
