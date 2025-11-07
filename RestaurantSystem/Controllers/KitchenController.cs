using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Data;

namespace RestaurantSystem.Controllers
{
    [Authorize(Roles = "Cozinha,Admin")]
    public class KitchenController : Controller
    {
        private readonly AppDbContext _ctx;
        public KitchenController(AppDbContext ctx) => _ctx = ctx;

        public IActionResult Index()
        {
            var list = _ctx.Orders
                        .Include(p => p.Product)
                        .Where(p => p.Section == "Cozinha" && p.Status != "Entregue")
                        .OrderBy(p => p.Data)
                        .ToList();
            return View(list);
        }

        [HttpPost]
        public IActionResult UpdateStatus(int id, string status)
        {
            var order = _ctx.Orders.Find(id);
            if (order == null) return NotFound();
            order.Status = status;
            _ctx.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
