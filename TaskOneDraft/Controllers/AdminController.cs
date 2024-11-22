using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;
using TaskOneDraft.Areas.Identity.Data;
using TaskOneDraft.Models;

namespace TaskOneDraft.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Action to generate CSV file for approved claims
        public async Task<IActionResult> ExportApprovedClaimsToCsv()
        {
            var approvedClaims = await _context.Claims
                .Where(c => c.Status == "Approved")
                .ToListAsync();

            if (!approvedClaims.Any())
            {
                TempData["Message"] = "No approved claims available to export.";
                TempData["MessageType"] = "info";
                return RedirectToAction("HRDashboard"); // Redirect to HR Dashboard (to be created later)
            }

            var csvBuilder = new StringBuilder();
            csvBuilder.AppendLine("LecturerID,FirstName,LastName,ClaimsPeriodStart,ClaimsPeriodEnd,HoursWorked,RatePerHour,TotalAmount,DescriptionOfWork");

            foreach (var claim in approvedClaims)
            {
                csvBuilder.AppendLine($"{claim.LecturerID}," +
                                       $"{claim.FirstName}," +
                                       $"{claim.LastName}," +
                                       $"{claim.ClaimsPeriodStart.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}," +
                                       $"{claim.ClaimsPeriodEnd.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}," +
                                       $"{claim.HoursWorked}," +
                                       $"{claim.RatePerHour}," +
                                       $"{claim.TotalAmount}," +
                                       $"\"{claim.DescriptionOfWork}\"");
            }

            var csvData = Encoding.UTF8.GetBytes(csvBuilder.ToString());
            var fileName = $"ApprovedClaims_{DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture)}.csv";

            return File(csvData, "text/csv", fileName);
        }

        // Placeholder for HR Dashboard
        public IActionResult HRDashboard()
        {
            // This will be the main dashboard for HR-related features (e.g., view claims, manage lecturers)
            return View();
        }
    }
}
