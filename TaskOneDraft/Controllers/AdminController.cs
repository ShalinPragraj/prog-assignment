using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Text;
using TaskOneDraft.Areas.Identity.Data;
using TaskOneDraft.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;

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

        // Action to generate PDF file for approved claims
        public async Task<IActionResult> ExportApprovedClaimsToPdf()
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

            using (MemoryStream memoryStream = new MemoryStream())
            {
                // Create a new PDF document
                Document pdfDoc = new Document(PageSize.A4, 25, 25, 30, 30);
                PdfWriter writer = PdfWriter.GetInstance(pdfDoc, memoryStream);
                pdfDoc.Open();

                // Add Title
                pdfDoc.Add(new Paragraph("Approved Claims Report")
                {
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18),
                    Alignment = Element.ALIGN_CENTER
                });
                pdfDoc.Add(new Paragraph($"Generated on: {DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)}\n\n"));

                // Create a table
                PdfPTable table = new PdfPTable(8); // Number of columns
                table.WidthPercentage = 100;
                table.AddCell("Lecturer ID");
                table.AddCell("First Name");
                table.AddCell("Last Name");
                table.AddCell("Period Start");
                table.AddCell("Period End");
                table.AddCell("Hours Worked");
                table.AddCell("Rate Per Hour");
                table.AddCell("Total Amount");

                // Add data rows
                foreach (var claim in approvedClaims)
                {
                    table.AddCell(claim.LecturerID);
                    table.AddCell(claim.FirstName);
                    table.AddCell(claim.LastName);
                    table.AddCell(claim.ClaimsPeriodStart.ToString("yyyy-MM-dd"));
                    table.AddCell(claim.ClaimsPeriodEnd.ToString("yyyy-MM-dd"));
                    table.AddCell(claim.HoursWorked.ToString());
                    table.AddCell(claim.RatePerHour.ToString("C", CultureInfo.InvariantCulture));
                    table.AddCell(claim.TotalAmount.ToString("C", CultureInfo.InvariantCulture));
                }

                pdfDoc.Add(table);
                pdfDoc.Close();

                // Return the PDF file
                return File(memoryStream.ToArray(), "application/pdf", $"ApprovedClaims_{DateTime.Now:yyyyMMddHHmmss}.pdf");
            }
        }

        // Action to generate PDF for a single claim
        public async Task<IActionResult> GenerateInvoice(int id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null || claim.Status != "Approved")
            {
                TempData["Message"] = "Claim not found or is not approved.";
                TempData["MessageType"] = "error";
                return RedirectToAction("List", "Claims");
            }

            using (MemoryStream memoryStream = new MemoryStream())
            {
                // Create a new PDF document
                Document pdfDoc = new Document(PageSize.A4, 25, 25, 30, 30);
                PdfWriter writer = PdfWriter.GetInstance(pdfDoc, memoryStream);
                pdfDoc.Open();

                // Add Title
                pdfDoc.Add(new Paragraph("Invoice")
                {
                    Font = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 18),
                    Alignment = Element.ALIGN_CENTER
                });
                pdfDoc.Add(new Paragraph($"Generated on: {DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)}\n\n"));

                // Add Claim Details
                pdfDoc.Add(new Paragraph($"Lecturer ID: {claim.LecturerID}"));
                pdfDoc.Add(new Paragraph($"Lecturer Name: {claim.FirstName} {claim.LastName}"));
                pdfDoc.Add(new Paragraph($"Claims Period: {claim.ClaimsPeriodStart:yyyy-MM-dd} to {claim.ClaimsPeriodEnd:yyyy-MM-dd}"));
                pdfDoc.Add(new Paragraph($"Hours Worked: {claim.HoursWorked}"));
                pdfDoc.Add(new Paragraph($"Rate Per Hour: {claim.RatePerHour:C}"));
                pdfDoc.Add(new Paragraph($"Total Amount: {claim.TotalAmount:C}"));
                pdfDoc.Add(new Paragraph($"Description: {claim.DescriptionOfWork}\n\n"));

                pdfDoc.Close();

                // Return the PDF file
                var fileName = $"Invoice_{claim.LecturerID}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
                return File(memoryStream.ToArray(), "application/pdf", fileName);
            }
        }
    }
}
