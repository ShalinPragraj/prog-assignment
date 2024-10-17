using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskOneDraft.Areas.Identity.Data;
using TaskOneDraft.Models;
using System.Diagnostics; // For logging
using System.IO; // For file handling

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

        [HttpPost]
        [Authorize(Roles = "Lecturer, Admin")]
        public async Task<IActionResult> Claims(TaskOneDraft.Models.Claims claims)
        {
            Debug.WriteLine("Form Submitted");

            if (ModelState.IsValid)
            {
                try
                {
                    // Calculate total amount
                    claims.TotalAmount = claims.HoursWorked * claims.RatePerHour;
                    // No need to set status again, it's already "Pending"
                    claims.FilePath = await HandleFileUploads(claims); // Handle file uploads

                    // Add claim to context and save changes
                    await _context.Claims.AddAsync(claims); // Use AddAsync for better performance
                    await _context.SaveChangesAsync();
                    Debug.WriteLine("Claim Saved Successfully");

                    return RedirectToAction(nameof(ClaimSubmitted));
                }
                catch (Exception ex)
                {
                    // Log error
                    Debug.WriteLine("Error saving claim: " + ex.Message);
                    ModelState.AddModelError(string.Empty, "An error occurred while saving the claim. Please try again.");
                }
            }
            else
            {
                Debug.WriteLine("ModelState Invalid: " + string.Join("; ", ModelState.Values
                                     .SelectMany(v => v.Errors)
                                     .Select(e => e.ErrorMessage)));
            }

            return View(claims); // Return view with validation errors
        }


        private async Task<string> HandleFileUploads(Claims claims)
        {
            if (claims.SupportingDocuments != null && claims.SupportingDocuments.Any())
            {
                string uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var filePaths = new List<string>(); // List to store all file paths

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

                        filePaths.Add(fileName); // Store each file path
                    }
                }

                return string.Join(";", filePaths); // Join paths with a separator to store multiple files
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

            TempData["Message"] = "Claim has been approved";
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

            TempData["Message"] = "Claim has been rejected";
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

        public IActionResult ClaimSubmitted()
        {
            return View();
        }
    }
}
