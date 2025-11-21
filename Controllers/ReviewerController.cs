using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CMCS.Models;
using CMCS.Data;

namespace CMCS.Controllers
{
    public class ReviewerController : Controller
    {
        private readonly AppDbContext _context;

        public ReviewerController(AppDbContext context)
        {
            _context = context;
        }

        // Coordinator Dashboard - Shows claims with Status = "Submitted"
        public IActionResult Coordinator()
        {
            var pendingClaims = _context.Claims
                .Include(c => c.Lecturer)
                .Include(c => c.ClaimItems)
                .Include(c => c.SupportingDocuments)
                .Where(c => c.Status == "Submitted")
                .OrderBy(c => c.DateSubmitted)
                .ToList();

            ViewData["Role"] = "Programme Coordinator";
            return View("Coordinator", pendingClaims);
        }

        // Manager Dashboard - Shows claims with Status = "ApprovedByCoordinator"
        public IActionResult Manager()
        {
            var approvedClaims = _context.Claims
                .Include(c => c.Lecturer)
                .Include(c => c.ProcessedByCoordinator)
                .Include(c => c.ClaimItems)
                .Include(c => c.SupportingDocuments)
                .Where(c => c.Status == "ApprovedByCoordinator")
                .OrderBy(c => c.DateProcessed)
                .ToList();

            ViewData["Role"] = "Academic Manager";
            return View("Manager", approvedClaims);
        }

        // Review Claim Details
        public IActionResult Review(int id, string fromRole = null)
        {
            var claim = _context.Claims
                .Include(c => c.Lecturer)
                .Include(c => c.ClaimItems)
                .Include(c => c.SupportingDocuments)
                .Include(c => c.ProcessedByCoordinator)
                .FirstOrDefault(c => c.ClaimId == id);

            if (claim == null) return NotFound();

            string userRole = !string.IsNullOrEmpty(fromRole) ? fromRole :
                            (HttpContext.Request.Headers["Referer"].ToString().Contains("/Reviewer/Manager") ? "Manager" : "Coordinator");

            ViewData["Role"] = userRole;
            ViewData["IsCoordinator"] = userRole == "Coordinator";
            ViewData["IsManager"] = userRole == "Manager";

            return View(claim);
        }

        [HttpPost]
        public IActionResult Approve(int id)
        {
            var claim = _context.Claims.Find(id);
            if (claim == null) return NotFound();

            var userRole = GetCurrentUserRole();

            if (userRole == "Coordinator" && claim.Status == "Submitted")
            {
                claim.Status = "ApprovedByCoordinator";
                claim.ProcessedByCoordinatorId = 2; // Coordinator user ID
                claim.DateProcessed = DateTime.Now;
                TempData["SuccessMessage"] = "Claim approved and forwarded to Academic Manager.";
            }
            else if (userRole == "Manager" && claim.Status == "ApprovedByCoordinator")
            {
                claim.Status = "ApprovedByManager";
                claim.ProcessedByManagerId = 3; // Manager user ID
                claim.DateProcessed = DateTime.Now;
                TempData["SuccessMessage"] = "Claim fully approved and settled.";
            }
            else
            {
                TempData["ErrorMessage"] = "Invalid action for current claim status.";
            }

            _context.SaveChanges();
            return RedirectToAction(userRole);
        }

        [HttpPost]
        public IActionResult Reject(int id, string rejectionReason)
        {
            var claim = _context.Claims.Find(id);
            if (claim == null) return NotFound();

            claim.Status = "Rejected";
            claim.RejectionReason = rejectionReason;
            claim.DateProcessed = DateTime.Now;

            var userRole = GetCurrentUserRole();
            if (userRole == "Coordinator")
                claim.ProcessedByCoordinatorId = 2;
            else
                claim.ProcessedByManagerId = 3;

            _context.SaveChanges();
            TempData["SuccessMessage"] = "Claim rejected successfully.";
            return RedirectToAction(userRole);
        }

        private string GetCurrentUserRole()
        {
            var referer = HttpContext.Request.Headers["Referer"].ToString();
            return referer.Contains("/Reviewer/Manager") ? "Manager" : "Coordinator";
        }
    }
}
