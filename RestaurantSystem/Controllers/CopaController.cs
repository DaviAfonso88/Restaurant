using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Data;

namespace RestaurantSystem.Controllers
{
    [Authorize(Roles = "Copa,Admin")]
    public class CopaController : Controller
    {
        private readonly AppDbContext _ctx;
        public CopaController(AppDbContext ctx) => _ctx = ctx;

        public IActionResult Index()
        {
            var list = _ctx.Orders
                        .Include(p => p.Product)
                        .Where(p => p.Section == "Copa" && p.Status != "Entregue")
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
