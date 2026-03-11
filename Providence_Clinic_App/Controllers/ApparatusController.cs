using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Providence_Clinic_App.Models;

namespace Providence_Clinic_App.Controllers
{
    public class ApparatusController : Controller
    {
        private readonly ProvidenceDbContext _db;

        public ApparatusController(ProvidenceDbContext db)
        {
            _db = db;
        }

       
        public async Task<IActionResult> Index()
        {
            var list = await _db.Apparatuses.ToListAsync();
            return View(list);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Apparatus a)
        {
            if (ModelState.IsValid)
            {
                _db.Apparatuses.Add(a); 
                await _db.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(a);
        }


        
        public async Task<IActionResult> Edit(int id)
        {
            var apparatus = await _db.Apparatuses.FindAsync(id);
            if (apparatus == null)
            {
                return NotFound();
            }
            return View(apparatus);
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Apparatus a)
        {
            if (id != a.AppId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Update(a);
                    await _db.SaveChangesAsync();
                    TempData["Success"] = "Apparatus updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_db.Apparatuses.Any(e => e.AppId == a.AppId))
                    {
                        return NotFound();
                    }
                    else { throw; }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(a);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var apparatus = await _db.Apparatuses.FindAsync(id);
            if (apparatus != null)
            {
                _db.Apparatuses.Remove(apparatus);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Equipment removed from lab inventory!";
            }
            else
            {
                TempData["Error"] = "Equipment not found!";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}