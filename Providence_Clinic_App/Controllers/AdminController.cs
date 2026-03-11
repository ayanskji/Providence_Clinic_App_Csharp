using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Providence_Clinic_App.Models;
using Microsoft.AspNetCore.Http;

namespace Providence_Clinic_App.Controllers
{
    public class AdminController : Controller
    {
        private readonly ProvidenceDbContext _db;

        public AdminController(ProvidenceDbContext db)
        {
            _db = db;
        }

        public async Task<IActionResult> Dashboard()
        {
            
            var role = HttpContext.Session.GetString("UserRole");
            if (string.IsNullOrEmpty(role) || role != "Admin")
            {
                
                return RedirectToAction("Login", "Account");
            }

            
            ViewBag.TotalMedicines = await _db.Medicines.CountAsync();
            ViewBag.TotalApparatus = await _db.Apparatuses.CountAsync();
            ViewBag.TotalSeminars = await _db.Seminars.CountAsync();
            ViewBag.TotalFeedbacks = await _db.Feedbacks.CountAsync();

            ViewBag.AdminName = HttpContext.Session.GetString("UserName");

            return View();
        }
    }
}