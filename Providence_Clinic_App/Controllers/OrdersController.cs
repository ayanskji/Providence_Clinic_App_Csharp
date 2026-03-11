using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore; 
using Providence_Clinic_App.Models;
using System.Linq;
using System.Threading.Tasks;

namespace Providence_Clinic_App.Controllers
{
    public class OrdersController : Controller
    {
        private readonly ProvidenceDbContext _db;

        public OrdersController(ProvidenceDbContext db)
        {
            _db = db;
        }

        
        public async Task<IActionResult> Index()
        {
            var orders = await _db.Orders.OrderByDescending(o => o.OrderDate).ToListAsync();
            return View(orders); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken] 
        public async Task<IActionResult> UpdateStatus(int orderId, string status)
        {
            var order = await _db.Orders.FindAsync(orderId);
            if (order == null)
            {
                return NotFound();
            }

            order.Status = status;
            await _db.SaveChangesAsync();

            TempData["Success"] = "Order status updated successfully!";
            return RedirectToAction(nameof(Index));
        }
    }
}