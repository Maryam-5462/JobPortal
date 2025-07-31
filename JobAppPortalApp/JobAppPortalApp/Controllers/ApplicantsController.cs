using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using JobAppPortalApp.Data;
using JobAppPortalApp.Models;
using Microsoft.AspNetCore.Authorization;

namespace JobAppPortalApp.Controllers
{
   
    public class ApplicantsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApplicantsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Applicants
        public async Task<IActionResult> Index()
        {
            var applicationDbContext = _context.Applicants.Include(a => a.JobPosition);
            return View(await applicationDbContext.ToListAsync());
        }

        // GET: Applicants/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var applicant = await _context.Applicants
                .Include(a => a.JobPosition)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (applicant == null)
            {
                return NotFound();
            }

            return View(applicant);
        }

        // GET: Applicants/Create
       [HttpGet]
        public IActionResult Create()
        {
            ViewData["JobPositionId"] = new SelectList(_context.JobPositions, "Id", "Title");
            return View();
        }

        // POST: Applicants/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.

      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Applicant applicant)
        {
            if (!ModelState.IsValid)
            {
                // Get specific validation errors for debugging
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                
                TempData["UploadError"] = "Model validation failed: " + string.Join(", ", errors);
                ViewData["JobPositionId"] = new SelectList(_context.JobPositions, "Id", "Title", applicant.JobPositionId);
                return View(applicant);
            }

            // Check if file was uploaded
            if (applicant.ResumeFile == null || applicant.ResumeFile.Length == 0)
            {
                TempData["UploadError"] = "Please select a resume file to upload.";
                ViewData["JobPositionId"] = new SelectList(_context.JobPositions, "Id", "Title", applicant.JobPositionId);
                return View(applicant);
            }

            try
            {
                var allowedExtensions = new[] { ".pdf", ".docx", ".jpg", ".png" };
                var extension = Path.GetExtension(applicant.ResumeFile.FileName).ToLower();

                if (!allowedExtensions.Contains(extension))
                {
                    TempData["UploadError"] = "Only PDF, DOCX, JPG, and PNG files are allowed.";
                    ViewData["JobPositionId"] = new SelectList(_context.JobPositions, "Id", "Title", applicant.JobPositionId);
                    return View(applicant);
                }

                // Check file size (10MB limit)
                if (applicant.ResumeFile.Length > 10 * 1024 * 1024)
                {
                    TempData["UploadError"] = "File size must be less than 10MB.";
                    ViewData["JobPositionId"] = new SelectList(_context.JobPositions, "Id", "Title", applicant.JobPositionId);
                    return View(applicant);
                }

                // Save file to wwwroot/Resumes
                var resumesFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Resumes");
                if (!Directory.Exists(resumesFolder))
                {
                    Directory.CreateDirectory(resumesFolder);
                }

                var fileName = Guid.NewGuid().ToString() + extension;
                var filePath = Path.Combine(resumesFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await applicant.ResumeFile.CopyToAsync(stream);
                }

                // Verify file was actually created
                if (!System.IO.File.Exists(filePath))
                {
                    TempData["UploadError"] = "Failed to save the uploaded file.";
                    ViewData["JobPositionId"] = new SelectList(_context.JobPositions, "Id", "Title", applicant.JobPositionId);
                    return View(applicant);
                }

                // Save file path to DB
                applicant.ResumeUrl = "/Resumes/" + fileName;

                _context.Applicants.Add(applicant);
                await _context.SaveChangesAsync();

                TempData["UploadSuccess"] = "Application submitted successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                TempData["UploadError"] = "Error: " + ex.Message;
                ViewData["JobPositionId"] = new SelectList(_context.JobPositions, "Id", "Title", applicant.JobPositionId);
                return View(applicant);
            }
        }


        // GET: Applicants/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var applicant = await _context.Applicants.FindAsync(id);
            if (applicant == null)
            {
                return NotFound();
            }
            ViewData["JobPositionId"] = new SelectList(_context.JobPositions, "Id", "Title", applicant.JobPositionId);
            return View(applicant);
        }

        // POST: Applicants/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FullName,Email,ResumeUrl,JobPositionId")] Applicant applicant)
        {
            if (id != applicant.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(applicant);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ApplicantExists(applicant.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["JobPositionId"] = new SelectList(_context.JobPositions, "Id", "Title", applicant.JobPositionId);
            return View(applicant);
        }

        // GET: Applicants/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var applicant = await _context.Applicants
                .Include(a => a.JobPosition)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (applicant == null)
            {
                return NotFound();
            }

            return View(applicant);
        }

        // POST: Applicants/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var applicant = await _context.Applicants.FindAsync(id);
            if (applicant != null)
            {
                _context.Applicants.Remove(applicant);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ApplicantExists(int id)
        {
            return _context.Applicants.Any(e => e.Id == id);
        }
    }
}
