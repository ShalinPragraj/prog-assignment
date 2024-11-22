using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using TaskOneDraft.Areas.Identity.Data;
using TaskOneDraft.Models;

namespace TaskOneDraft.Controllers
{
    public class ClaimsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ClaimsController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _webHostEnvironment = webHostEnvironment ?? throw new ArgumentNullException(nameof(webHostEnvironment));
        }

        // GET: Claims/SubmitClaims (For Lecturer)
        [Authorize(Roles = "Lecturer, Admin")]
        public IActionResult Claims()
        {
            return View();
        }

        // POST: Claims/SubmitClaims
        [HttpPost]
        [Authorize(Roles = "Lecturer, Admin")]
        public async Task<IActionResult> Claims(Claims claims)
        {
            Debug.WriteLine("Form Submitted");

            if (ModelState.IsValid)
            {
                try
                {
                    // Calculate total amount
                    claims.TotalAmount = claims.HoursWorked * claims.RatePerHour;

                    // Handle file uploads and set file details
                    claims.FilePath = await HandleFileUploads(claims);

                    // Set default status as Pending
                    claims.Status = "Pending";

                    // Add the claim to the database
                    await _context.Claims.AddAsync(claims);
                    await _context.SaveChangesAsync();

                    Debug.WriteLine("Claim Saved Successfully");

                    // Toastr success notification
                    TempData["Message"] = "Claim submitted successfully!";
                    TempData["MessageType"] = "success";

                    return RedirectToAction(nameof(List));
                }
                catch (Exception ex)
                {
                    // Log any errors
                    Debug.WriteLine("Error saving claim: " + ex.Message);

                    // Set Toastr error notification
                    TempData["Message"] = "An error occurred while saving the claim. Please try again.";
                    TempData["MessageType"] = "error";
                }
            }
            else
            {
                Debug.WriteLine("ModelState Invalid: " + string.Join("; ", ModelState.Values
                                     .SelectMany(v => v.Errors)
                                     .Select(e => e.ErrorMessage)));

                // Toastr error notification for validation failure
                TempData["Message"] = "Please correct the errors in the form.";
                TempData["MessageType"] = "error";
            }

            return View(claims); // Return the form with validation errors if any
        }

        // Helper method to handle file uploads
        private async Task<string> HandleFileUploads(Claims claims)
        {
            if (claims.SupportingDocuments != null && claims.SupportingDocuments.Any())
            {
                string uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");

                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var filePaths = new List<string>();

                foreach (var file in claims.SupportingDocuments)
                {
                    if (file.Length > 0)
                    {
                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                        string filePath = Path.Combine(uploadPath, fileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        // Add details to the Claims object
                        claims.FilePath = filePath;        // Store file path
                        claims.FileName = file.FileName;   // Store original file name
                        claims.FileType = file.ContentType; // Store file type 
                        claims.FileSize = file.Length;      // Store file size in bytes

                        filePaths.Add(fileName);
                    }
                }

                // Return concatenated file paths if multiple files are uploaded
                return string.Join(";", filePaths);
            }

            return null;
        }

        // GET: Claims/List (For All Roles)
        [Authorize(Roles = "Lecturer, Programme Coordinator, Academic Manager, Admin")]
        public async Task<IActionResult> List()
        {
            var claims = await _context.Claims.ToListAsync();
            return View(claims);
        }

        // GET: Claims/DownloadFile
        [Authorize]
        public IActionResult DownloadFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                TempData["Message"] = "File not found.";
                TempData["MessageType"] = "error";
                return RedirectToAction("List");
            }

            var uploadsPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
            var fullPath = Path.Combine(uploadsPath, filePath);

            if (!System.IO.File.Exists(fullPath))
            {
                TempData["Message"] = "File not found on the server.";
                TempData["MessageType"] = "error";
                return RedirectToAction("List");
            }

            var fileBytes = System.IO.File.ReadAllBytes(fullPath);
            var fileName = Path.GetFileName(fullPath);
            return File(fileBytes, "application/octet-stream", fileName);
        }

        // POST: Claims/Approve
        [HttpPost]
        [Authorize(Roles = "Programme Coordinator, Academic Manager, Admin")]
        public async Task<IActionResult> Approve(int id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null)
            {
                TempData["Message"] = "Claim not found";
                TempData["MessageType"] = "error";
                return RedirectToAction("List");
            }

            claim.Status = "Approved";
            await _context.SaveChangesAsync();

            TempData["Message"] = "Claim approved successfully!";
            TempData["MessageType"] = "success";
            return RedirectToAction("List");
        }

        // POST: Claims/Reject
        [HttpPost]
        [Authorize(Roles = "Programme Coordinator, Academic Manager, Admin")]
        public async Task<IActionResult> Reject(int id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null)
            {
                TempData["Message"] = "Claim not found";
                TempData["MessageType"] = "error";
                return RedirectToAction("List");
            }

            claim.Status = "Rejected";
            await _context.SaveChangesAsync();

            TempData["Message"] = "Claim rejected successfully!";
            TempData["MessageType"] = "error";
            return RedirectToAction("List");
        }

        // POST: Claims/Delete (Only Admin can delete claims)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null)
            {
                TempData["Message"] = "Claim not found";
                TempData["MessageType"] = "error";
                return RedirectToAction("List");
            }

            _context.Claims.Remove(claim);
            await _context.SaveChangesAsync();

            TempData["Message"] = "Claim deleted successfully!";
            TempData["MessageType"] = "success";
            return RedirectToAction("List");
        }

        // POST: Claims/AutomateVerification
        [HttpPost]
        [Authorize(Roles = "Programme Coordinator, Academic Manager, Admin")]
        public async Task<IActionResult> AutomateVerification(int id)
        {
            var claim = await _context.Claims.FindAsync(id);
            if (claim == null)
            {
                TempData["Message"] = "Claim not found";
                TempData["MessageType"] = "error";
                return RedirectToAction("List");
            }

            if (claim.HoursWorked > 200 || claim.RatePerHour > 1000)
            {
                claim.Status = "Rejected";
                TempData["Message"] = "Claim automatically rejected: Hours worked or hourly rate exceeded the allowed limits.";
                TempData["MessageType"] = "error";
            }
            else
            {
                claim.Status = "Approved";
                TempData["Message"] = "Claim automatically approved.";
                TempData["MessageType"] = "success";
            }

            await _context.SaveChangesAsync();
            return RedirectToAction("List");
        }
    }
}
