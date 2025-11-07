using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.Data;
using RestaurantSystem.Models;
using System.Linq;

namespace RestaurantSystem.Controllers
{
    [Authorize] 
    public class HomeController : Controller
    {
        private readonly AppDbContext _ctx;
        public HomeController(AppDbContext ctx) => _ctx = ctx;

        private void LoadProducts()
        {
            ViewBag.Products = new SelectList(_ctx.Products.ToList(), "Id", "Name");
        }

        public IActionResult Index()
        {
            // Busca todos os pedidos
            var orders = _ctx.Orders
                             .Include(o => o.Product)
                             .OrderByDescending(o => o.Data)
                             .ToList();

            LoadProducts();

            return View(orders);
        }

        [HttpPost]
        public IActionResult CreateOrder(int ProductId, int Quantity, string Table, string Applicant)
        {
            var produto = _ctx.Products.Find(ProductId);
            if (produto == null) return NotFound();

            var type = produto.Type?.Trim().ToLower();
            var section = type == "cozinha" ? "Cozinha" : "Copa";

            var order = new Order
            {
                ProductId = produto.Id,
                Quantity = Quantity,
                Table = Table,
                Applicant = Applicant,
                Status = "Em preparo",
                Section = section,
                Data = DateTime.Now
            };

            _ctx.Orders.Add(order);
            _ctx.SaveChanges();

            return RedirectToAction(nameof(Index));
        }
    }
}