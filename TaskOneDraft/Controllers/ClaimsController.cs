using Microsoft.AspNetCore.Authorization;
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
            _context = context;
            _webHostEnvironment = webHostEnvironment;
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

                    // Handle file uploads and set file path
                    claims.FilePath = await HandleFileUploads(claims);

                    // Add the claim to the database
                    await _context.Claims.AddAsync(claims);
                    await _context.SaveChangesAsync();

                    Debug.WriteLine("Claim Saved Successfully");

                    // Toastr success notification
                    TempData["Message"] = "Claim submitted successfully!";
                    TempData["MessageType"] = "success";

                    return RedirectToAction(nameof(ClaimSubmitted));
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

                        filePaths.Add(fileName);
                    }
                }

                // Join multiple file paths if needed
                return string.Join(";", filePaths);
            }

            return null;
        }

        // GET: Claims/ClaimSubmitted (Confirmation Page)
        public IActionResult ClaimSubmitted()
        {
            return View();
        }

        // GET: Claims/List (For All Roles)
        [Authorize(Roles = "Lecturer, Programme Coordinator, Academic Manager, Admin")]
        public async Task<IActionResult> List()
        {
            var claims = await _context.Claims.ToListAsync();
            return View(claims);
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

            // Automated validation logic
            if (!IsClaimValid(claim, out string validationMessage))
            {
                TempData["Message"] = validationMessage;
                TempData["MessageType"] = "error";
                return RedirectToAction("List");
            }

            // Approve the claim
            claim.Status = "Approved";
            await _context.SaveChangesAsync();

            TempData["Message"] = "Claim has been approved successfully!";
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

            // Reject the claim
            claim.Status = "Rejected";
            await _context.SaveChangesAsync();

            TempData["Message"] = "Claim has been rejected.";
            TempData["MessageType"] = "error";
            return RedirectToAction("List");
        }

        // Helper Method for Validation
        private bool IsClaimValid(Claims claim, out string validationMessage)
        {
            // validation rules
            const int minHours = 1;
            const int maxHours = 200;
            const int minRate = 50; // Minimum rate per hour
            const int maxRate = 1000; // Maximum rate per hour

            // Check Hours Worked
            if (claim.HoursWorked < minHours || claim.HoursWorked > maxHours)
            {
                validationMessage = $"Invalid hours worked. Must be between {minHours} and {maxHours}.";
                return false;
            }

            // Check Rate Per Hour
            if (claim.RatePerHour < minRate || claim.RatePerHour > maxRate)
            {
                validationMessage = $"Invalid rate per hour. Must be between {minRate} and {maxRate}.";
                return false;
            }

            // Check Total Amount Calculation
            if (claim.TotalAmount != claim.HoursWorked * claim.RatePerHour)
            {
                validationMessage = "Total amount does not match the calculated value.";
                return false;
            }

            validationMessage = string.Empty; // No validation errors
            return true;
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

            TempData["Message"] = "Claim has been deleted";
            TempData["MessageType"] = "success";
            return RedirectToAction("List");
        }

        // POST: Claims/DeleteAll (For Admins)
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteAllClaims()
        {
            var allClaims = await _context.Claims.ToListAsync();
            _context.Claims.RemoveRange(allClaims);
            await _context.SaveChangesAsync();

            TempData["Message"] = "All claims have been deleted";
            TempData["MessageType"] = "success";
            return RedirectToAction("List");
        }
    }
}
