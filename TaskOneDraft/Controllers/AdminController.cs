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

        // GET: Admin/HRDashboard
        public IActionResult HRDashboard()
        {
            // Placeholder: Can add dashboard summaries, charts, or quick actions here
            return View();
        }

        // GET: Admin/Lecturers
        public async Task<IActionResult> Lecturers()
        {
            var lecturers = await _context.Users
                .Where(u => u.UserRole == "Lecturer")
                .ToListAsync();

            return View(lecturers);
        }

        // GET: Admin/DeleteLecturer
        public async Task<IActionResult> DeleteLecturer(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["Message"] = "Lecturer ID is missing.";
                TempData["MessageType"] = "error";
                return RedirectToAction(nameof(Lecturers));
            }

            var lecturer = await _context.Users.FindAsync(id);
            if (lecturer == null || lecturer.UserRole != "Lecturer")
            {
                TempData["Message"] = "Lecturer not found.";
                TempData["MessageType"] = "error";
                return RedirectToAction(nameof(Lecturers));
            }

            return View(lecturer);
        }

        // POST: Admin/DeleteLecturer
        [HttpPost, ActionName("DeleteLecturer")]
        public async Task<IActionResult> ConfirmDeleteLecturer(string id)
        {
            var lecturer = await _context.Users.FindAsync(id);
            if (lecturer == null || lecturer.UserRole != "Lecturer")
            {
                TempData["Message"] = "Lecturer not found.";
                TempData["MessageType"] = "error";
                return RedirectToAction(nameof(Lecturers));
            }

            _context.Users.Remove(lecturer);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Lecturer deleted successfully.";
            TempData["MessageType"] = "success";
            return RedirectToAction(nameof(Lecturers));
        }

        // GET: Admin/EditLecturer
        public async Task<IActionResult> EditLecturer(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                TempData["Message"] = "Lecturer ID is missing.";
                TempData["MessageType"] = "error";
                return RedirectToAction(nameof(Lecturers));
            }

            var lecturer = await _context.Users.FindAsync(id);
            if (lecturer == null || lecturer.UserRole != "Lecturer")
            {
                TempData["Message"] = "Lecturer not found.";
                TempData["MessageType"] = "error";
                return RedirectToAction(nameof(Lecturers));
            }

            return View(lecturer);
        }

        // POST: Admin/EditLecturer
        [HttpPost]
        public async Task<IActionResult> EditLecturer(ApplicationUser lecturer)
        {
            if (!ModelState.IsValid)
            {
                return View(lecturer);
            }

            var existingLecturer = await _context.Users.FindAsync(lecturer.Id);
            if (existingLecturer == null || existingLecturer.UserRole != "Lecturer")
            {
                TempData["Message"] = "Lecturer not found.";
                TempData["MessageType"] = "error";
                return RedirectToAction(nameof(Lecturers));
            }

            existingLecturer.FirstName = lecturer.FirstName;
            existingLecturer.LastName = lecturer.LastName;
            existingLecturer.Email = lecturer.Email;

            await _context.SaveChangesAsync();

            TempData["Message"] = "Lecturer details updated successfully.";
            TempData["MessageType"] = "success";
            return RedirectToAction(nameof(Lecturers));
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
                return RedirectToAction(nameof(HRDashboard));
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
    }
}
