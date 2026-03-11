using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Providence_Clinic_App.Models; 

namespace Providence_Clinic_App.Controllers
{
    public class MedicinesController : Controller
    {
        private readonly ProvidenceDbContext _db;

        public MedicinesController(ProvidenceDbContext db)
        {
            _db = db;
        }

        
        public async Task<IActionResult> Index()
        {
            var data = await _db.Medicines.ToListAsync();
            return View(data);
        }

         
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Medicine m)
        {
            
            bool exists = await _db.Medicines.AnyAsync(x => x.MedCode == m.MedCode);

            if (exists)
            {
                
                ModelState.AddModelError("MedCode", "Code is already in database ( " + m.MedCode + " )");
            }

            if (ModelState.IsValid)
            {
                _db.Medicines.Add(m);
                await _db.SaveChangesAsync(); 
                return RedirectToAction("Index");
            }

           
            return View(m);
        }
        
        public async Task<IActionResult> Edit(int id)
        {
            var medicine = await _db.Medicines.FindAsync(id);
            if (medicine == null)
            {
                return NotFound();
            }
            return View(medicine);
        }

       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Medicine m)
        {
            if (id != m.MedId) 
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _db.Update(m);
                    await _db.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_db.Medicines.Any(e => e.MedId == m.MedId))
                    {
                        return NotFound();
                    }
                    else { throw; }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(m);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var medicine = await _db.Medicines.FindAsync(id);
            if (medicine != null)
            {
                _db.Medicines.Remove(medicine);
                await _db.SaveChangesAsync();
                TempData["Success"] = "Medicine deleted successfully!";
            }
            else
            {
                TempData["Error"] = "Medicine not found!";
            }
            return RedirectToAction(nameof(Index));
        }
        public IActionResult Shop()
        {
           
            var medicines = _db.Medicines.Where(m => m.StockQuantity > 0).ToList();
            return View(medicines);
        }

        
        public async Task<IActionResult> Details(int id)
        {
            var medicine = await _db.Medicines.FindAsync(id);
            if (medicine == null) return NotFound();
            return View(medicine);
        }

        
        [HttpPost]
        public IActionResult PlaceOrder(int medId, int qty)
        {
           
            var currentUserName = HttpContext.Session.GetString("UserName") ?? "Guest";

            var medicine = _db.Medicines.Find(medId);

            if (medicine == null || medicine.StockQuantity < qty)
            {
                TempData["Error"] = "Sorry, stock level changed or item not found!";
                return RedirectToAction("Shop");
            }

            decimal currentPrice = medicine.Price ?? 0;
            decimal total = currentPrice * qty;

            try
            {
                
                var order = new Order
                {
                    UserName = currentUserName, 
                    OrderDate = DateTime.Now,
                    TotalAmount = total,
                    Status = "Pending"
                };
                _db.Orders.Add(order);
                _db.SaveChanges(); 

                
                var orderDetail = new OrderDetail
                {
                    OrderId = order.OrderId,
                    MedicineId = medicine.MedId, 
                    Quantity = qty,
                    PriceAtTimeOfOrder = currentPrice
                };
                _db.OrderDetails.Add(orderDetail);

                
                medicine.StockQuantity -= qty;

                _db.SaveChanges();

                TempData["Success"] = $"Congrats! Your is placed (Qty: {qty}) .";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "System error: " + ex.Message;
            }

            return RedirectToAction("Shop");
        }
    }
}