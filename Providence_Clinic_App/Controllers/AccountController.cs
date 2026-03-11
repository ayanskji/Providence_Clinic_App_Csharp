using Microsoft.AspNetCore.Mvc;
using Providence_Clinic_App.Models;
using Microsoft.AspNetCore.Http; 
using System.Linq;

namespace Providence_Clinic_App.Controllers;

public class AccountController : Controller
{
    private readonly ProvidenceDbContext _context; 

    public AccountController(ProvidenceDbContext context)
    {
        _context = context;
    }

    public IActionResult Login() => View();

    [HttpPost]
    public IActionResult Verify(string Username, string Password)
    {
      
        var user = _context.Users.FirstOrDefault(u => u.Username == Username && u.Password == Password);

        if (user != null)
        {
            
            HttpContext.Session.Clear();

           
            HttpContext.Session.SetString("UserRole", user.Role ?? "User");
            HttpContext.Session.SetString("UserName", user.FullName ?? user.Username);

         
            if (user.Role == "Admin")
            {
                
                return RedirectToAction("Index", "Orders");
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        ViewBag.Error = "Invalid credentials!";
        return View("Login");
    }
  
    public IActionResult Register() => View();


    [HttpPost]
    public IActionResult Register(User user)
    {
        if (ModelState.IsValid)
        {
            user.CreatedAt = DateTime.Now;

           
            if (user.Username.ToLower().Contains("admin"))
                user.Role = "Admin";
            else
                user.Role = "User";

            _context.Users.Add(user);
            _context.SaveChanges();
            return RedirectToAction("Login");
        }
        return View(user);
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}