using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Providence_Clinic_App.Models;

namespace Providence_Clinic_App.Controllers
{
    public class SeminarsController : Controller
    {
        private readonly ProvidenceDbContext _db;

        public SeminarsController(ProvidenceDbContext db)
        {
            _db = db;
        }

        
        public async Task<IActionResult> Index()
        {
            var list = await _db.Seminars.ToListAsync();
            return View(list);
        }

        
        public IActionResult Create()
        {
            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Seminar s)
        {
            if (ModelState.IsValid)
            {
                _db.Seminars.Add(s);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Seminar scheduled successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(s);
        }

        
        public async Task<IActionResult> Edit(int id)
        {
            var seminar = await _db.Seminars.FindAsync(id);
            if (seminar == null) return NotFound();
            return View(seminar);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Seminar s)
        {
            if (id != s.SeminarId) return NotFound();

            if (ModelState.IsValid)
            {
                _db.Update(s);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Seminar details updated!";
                return RedirectToAction(nameof(Index));
            }
            return View(s);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var seminar = await _db.Seminars.FindAsync(id);
            if (seminar != null)
            {
                _db.Seminars.Remove(seminar);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Seminar deleted!";
            }
            return RedirectToAction(nameof(Index));
        }
        
        public async Task<IActionResult> Education()
        {
           
            var data = await _db.Seminars.ToListAsync();

            
            return View(data);
        }
    }
}