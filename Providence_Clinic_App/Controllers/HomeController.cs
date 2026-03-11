using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Providence_Clinic_App.Models;
using Microsoft.EntityFrameworkCore; 

namespace Providence_Clinic_App.Controllers;

public class HomeController : Controller
{
    
    private readonly ProvidenceDbContext _db;

        public HomeController(ProvidenceDbContext db)
    {
        _db = db;
    }

    public IActionResult Index()
    {
        var user = HttpContext.Session.GetString("UserName");

        if (string.IsNullOrEmpty(user))
        {
            
            return RedirectToAction("Login", "Account");
        }

        return View();
    }

    
    public async Task<IActionResult> Education()
    {
        
        var seminars = await _db.Seminars.OrderBy(s => s.SeminarDate).ToListAsync();

        
        return View(seminars ?? new List<Seminar>());
    }

    public async Task<IActionResult> Scientific()
    {
        
        var apparatusList = await _db.Apparatuses.ToListAsync();

        
        return View(apparatusList);
    }

    public async Task<IActionResult> Medical()  {
        var medicines = await _db.Medicines.ToListAsync();
        return View(medicines ?? new List<Medicine>());
    }

      public IActionResult ContactUs()
    {
        return View(); 
    }

    
    [HttpPost]
    public async Task<IActionResult> ContactUs(Feedback feedback)
    {
        if (ModelState.IsValid)
        {
            
            _db.Feedbacks.Add(feedback);
            await _db.SaveChangesAsync();

            
            TempData["Success"] = "Thank you! Your feedback has been submitted successfully.";

            
            return RedirectToAction("ContactUs");
        }
        return View(feedback);
    }
    public IActionResult AboutUs()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}