using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantSystem.Data;
using RestaurantSystem.Models;

namespace RestaurantSystem.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ProductsController : Controller
    {
        private readonly AppDbContext _ctx;
        public ProductsController(AppDbContext ctx) => _ctx = ctx;

        public IActionResult Index() => View(_ctx.Products.ToList());

        public IActionResult Create() => View();
        [HttpPost]
        public IActionResult Create(Product model)
        {
            if (!ModelState.IsValid) return View(model);
            _ctx.Products.Add(model);
            _ctx.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var p = _ctx.Products.Find(id);
            if (p == null) return NotFound();
            return View(p);
        }
        [HttpPost]
        public IActionResult Edit(Product model)
        {
            if (!ModelState.IsValid) return View(model);
            _ctx.Products.Update(model);
            _ctx.SaveChanges();
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var p = _ctx.Products.Find(id);
            if (p == null) return NotFound();
            return View(p);
        }
        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            var p = _ctx.Products.Find(id);
            if (p != null) _ctx.Products.Remove(p);
            _ctx.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
