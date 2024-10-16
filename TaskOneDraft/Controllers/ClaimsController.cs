using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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

        // POST: Claims/Create (For Lecturer)
        [HttpPost]
        [Authorize(Roles = "Lecturer, Admin")]
        public async Task<IActionResult> Claims(Claims claims)
        {
            if (ModelState.IsValid)
            {
                if (claims.SupportingDocuments != null && claims.SupportingDocuments.Any())
                {
                    string uploadPath = Path.Combine(_webHostEnvironment.WebRootPath, "uploads");
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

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

                            claims.FilePath = fileName;
                        }
                    }
                }

                claims.TotalAmount = claims.HoursWorked * claims.RatePerHour;
                claims.Status = "Pending"; // Status is set to Pending by default
                _context.Add(claims);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(ClaimSubmitted));
            }

            return View(claims);
        }

        // GET: Claims/List (For All Roles)
        [Authorize(Roles = "Lecturer, Programme Coordinator, Academic Manager, Admin")]
        public async Task<IActionResult> List()
        {
            var claims = await _context.Claims.ToListAsync();
            return View(claims);
        }

        // POST: Claims/Approve (For Academic Manager, Programme Coordinator, and Admin)
        [HttpPost]
        [Authorize(Roles = "Programme Coordinator, Academic Manager, Admin")]
        public IActionResult Approve(int id)
        {
            var claim = _context.Claims.Find(id);
            if (claim == null)
            {
                TempData["Message"] = "Claim not found";
                TempData["MessageType"] = "error";
                return RedirectToAction("List");
            }

            claim.Status = "Approved";
            _context.SaveChanges();

            TempData["Message"] = "Claim has been approved";
            TempData["MessageType"] = "success";
            return RedirectToAction("List");
        }

        // POST: Claims/Reject (For Academic Manager, Programme Coordinator, and Admin)
        [HttpPost]
        [Authorize(Roles = "Programme Coordinator, Academic Manager, Admin")]
        public IActionResult Reject(int id)
        {
            var claim = _context.Claims.Find(id);
            if (claim == null)
            {
                TempData["Message"] = "Claim not found";
                TempData["MessageType"] = "error";
                return RedirectToAction("List");
            }

            claim.Status = "Rejected";
            _context.SaveChanges();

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

        // POST: Claims/DeleteAll (For Admins, to delete all claims)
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
