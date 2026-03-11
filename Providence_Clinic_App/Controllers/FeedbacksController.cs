using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Providence_Clinic_App.Models;

namespace Providence_Clinic_App.Controllers
{
    public class FeedbacksController : Controller
    {
        private readonly ProvidenceDbContext _db;

        public FeedbacksController(ProvidenceDbContext db)
        {
            _db = db;
        }


        public async Task<IActionResult> Index()
        {
            
            var list = await _db.Feedbacks.OrderByDescending(f => f.SubmittedAt).ToListAsync();
            return View(list);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _db.Feedbacks.FindAsync(id);
            if (data != null)
            {
                _db.Feedbacks.Remove(data);
                await _db.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}