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
                claims.Status = "Pending Verification"; // Claim submitted by lecturer is marked as pending verification
                _context.Add(claims);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(ClaimSubmitted));
            }

            return View(claims);
        }

        // GET: Claims/VerifyClaims (For Programme Coordinator)
        [Authorize(Roles = "Programme Coordinator, Admin")] // Admins can access this page as well
        public async Task<IActionResult> VerifyClaims()
        {
            var claims = await _context.Claims
                .Where(c => c.Status == "Pending Verification")
                .ToListAsync();

            return View(claims);
        }

        // POST: Claims/Verify (Programme Coordinator verifies the claim)
        [HttpPost]
        [Authorize(Roles = "Programme Coordinator, Admin")]
        public IActionResult Verify(int id)
        {
            var claim = _context.Claims.Find(id);
            if (claim == null)
            {
                TempData["Message"] = "Claim not found";
                TempData["MessageType"] = "error";
                return RedirectToAction("VerifyClaims");
            }

            claim.Status = "Verified";
            _context.SaveChanges();

            TempData["Message"] = "Claim has been verified";
            TempData["MessageType"] = "success";
            return RedirectToAction("VerifyClaims");
        }

        // GET: Claims/ApproveClaims (For Academic Manager)
        [Authorize(Roles = "Academic Manager, Admin")] // Admins can access this page as well
        public async Task<IActionResult> ApproveClaims()
        {
            var claims = await _context.Claims
                .Where(c => c.Status == "Verified")
                .ToListAsync();

            return View(claims);
        }

        // POST: Claims/Approve (Academic Manager approves the claim)
        [HttpPost]
        [Authorize(Roles = "Academic Manager, Admin")]
        public IActionResult Approve(int id)
        {
            var claim = _context.Claims.Find(id);
            if (claim == null)
            {
                TempData["Message"] = "Claim not found";
                TempData["MessageType"] = "error";
                return RedirectToAction("ApproveClaims");
            }

            claim.Status = "Approved";
            _context.SaveChanges();

            TempData["Message"] = "Claim has been approved";
            TempData["MessageType"] = "success";
            return RedirectToAction("ApproveClaims");
        }

        // POST: Claims/Reject (Academic Manager rejects the claim)
        [HttpPost]
        [Authorize(Roles = "Academic Manager, Admin")]
        public IActionResult Reject(int id)
        {
            var claim = _context.Claims.Find(id);
            if (claim == null)
            {
                TempData["Message"] = "Claim not found";
                TempData["MessageType"] = "error";
                return RedirectToAction("ApproveClaims");
            }

            claim.Status = "Rejected";
            _context.SaveChanges();

            TempData["Message"] = "Claim has been rejected";
            TempData["MessageType"] = "error";
            return RedirectToAction("ApproveClaims");
        }

        public IActionResult ClaimSubmitted()
        {
            return View();
        }
    }
}
