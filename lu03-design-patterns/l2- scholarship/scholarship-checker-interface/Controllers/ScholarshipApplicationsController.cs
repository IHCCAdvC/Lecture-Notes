using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ScholarshipChecker.Data;
using ScholarshipChecker.Models;

namespace ScholarshipChecker.Controllers
{
    public class ScholarshipApplicationsController : Controller
    {
        private readonly ScholarshipCheckerContext _context;

        private string DetermineScholarshipDecision(ScholarshipApplication application)
        {


//             If the student has a disciplinary record, deny the application.
            if (application.HasDisciplinaryRecord)
            {
                return "Denied: Disciplinary Record";
            }

// If the student has a GPA of at least 3.5 and at least 30 credits, approve the application.
            if (application.GPA >= 3.5 && application.CreditsCompleted >= 30)
            {
                return "Approved";
            }

// If the student has a GPA of at least 3.0 and at least 45 credits, approve the application.
            if (application.GPA >= 3.0 && application.CreditsCompleted >= 45)
            {
                return "Approed";
            }

            return "Denied: Does not meet GPA and Credits Criteria";
// Otherwise, deny the application.
        }

        public ScholarshipApplicationsController(ScholarshipCheckerContext context)
        {
            _context = context;
        }

        // GET: ScholarshipApplications
        public async Task<IActionResult> Index()
        {
            return View(await _context.ScholarshipApplication.ToListAsync());
        }

        // GET: ScholarshipApplications/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var scholarshipApplication = await _context.ScholarshipApplication
                .FirstOrDefaultAsync(m => m.Id == id);
            if (scholarshipApplication == null)
            {
                return NotFound();
            }

            return View(scholarshipApplication);
        }

        // GET: ScholarshipApplications/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ScholarshipApplications/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,StudentName,GPA,CreditsCompleted,HasDisciplinaryRecord")] ScholarshipApplication scholarshipApplication)
        {
            if (ModelState.IsValid) // this is checking, if all the requirements are fulfilled
            {
                //
                scholarshipApplication.Decision = DetermineScholarshipDecision(scholarshipApplication);
                _context.Add(scholarshipApplication);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Details), new {id = scholarshipApplication.Id});
            }
            return View(scholarshipApplication);
        }

        // GET: ScholarshipApplications/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var scholarshipApplication = await _context.ScholarshipApplication.FindAsync(id);
            if (scholarshipApplication == null)
            {
                return NotFound();
            }
            return View(scholarshipApplication);
        }

        // POST: ScholarshipApplications/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,StudentName,GPA,CreditsCompleted,HasDisciplinaryRecord")] ScholarshipApplication scholarshipApplication)
        {
            if (id != scholarshipApplication.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    scholarshipApplication.Decision = DetermineScholarshipDecision(scholarshipApplication);
                    _context.Update(scholarshipApplication);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ScholarshipApplicationExists(scholarshipApplication.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Details), new {id = scholarshipApplication.Id});
            }
            return View(scholarshipApplication);
        }

        // GET: ScholarshipApplications/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var scholarshipApplication = await _context.ScholarshipApplication
                .FirstOrDefaultAsync(m => m.Id == id);
            if (scholarshipApplication == null)
            {
                return NotFound();
            }

            return View(scholarshipApplication);
        }

        // POST: ScholarshipApplications/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var scholarshipApplication = await _context.ScholarshipApplication.FindAsync(id);
            if (scholarshipApplication != null)
            {
                _context.ScholarshipApplication.Remove(scholarshipApplication);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ScholarshipApplicationExists(int id)
        {
            return _context.ScholarshipApplication.Any(e => e.Id == id);
        }
    }
}
