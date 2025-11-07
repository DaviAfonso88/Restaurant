using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using RestaurantSystem.Data;
using RestaurantSystem.Models;

namespace RestaurantSystem.Controllers
{
    [Authorize]
    public class OrdersController : Controller
    {
        private readonly AppDbContext _ctx;
        public OrdersController(AppDbContext ctx) => _ctx = ctx;

        private void LoadProducts()
        {
            var produtos = _ctx.Products
                               .Select(p => new { p.Id, NameWithType = $"{p.Name} ({p.Type})" })
                               .ToList();
            ViewBag.Products = new SelectList(produtos, "Id", "NameWithType");
        }

        public IActionResult Index()
        {
            var list = _ctx.Orders
                           .Include(o => o.Product)
                           .OrderByDescending(o => o.Data)
                           .ToList();
            return View(list);
        }

        public IActionResult Create()
        {
            LoadProducts();
            return View();
        }

        [HttpPost]
        public IActionResult Create(Order order)
        {
            if (!ModelState.IsValid)
            {
                LoadProducts();
                return View(order);
            }

            var product = _ctx.Products.FirstOrDefault(p => p.Id == order.ProductId);
            if (product == null)
            {
                ModelState.AddModelError("ProductId", "Produto não encontrado.");
                LoadProducts();
                return View(order);
            }

            var type = product.Type?.Trim().ToLower();
            order.Section = type == "cozinha" ? "Cozinha" : "Copa";
            order.Status = "Em preparo";
            order.Data = DateTime.Now;

            _ctx.Orders.Add(order);
            _ctx.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

        public IActionResult History()
        {
            var list = _ctx.Orders
                           .Include(o => o.Product)
                           .Where(o => o.Status == "Entregue")
                           .OrderByDescending(o => o.Data)
                           .ToList();
            return View(list);
        }
    }
}