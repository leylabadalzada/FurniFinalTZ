using Furni.Web.Data;
using Furni.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Furni.Web.Controllers
{
    public class ShopController : Controller
    {
        readonly IProductService _service;
        private readonly AppDbContext _context;

        public ShopController(IProductService service, AppDbContext context)
        {
            _service = service;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _service.GetAll());
        }

        public async Task<IActionResult> Detail(int id)
        {
            var product = await _service.GetById(id);

            var reviews = await _context.Reviews
                .Where(r => r.ProductId == id)
                .ToListAsync();

            ViewBag.Reviews = reviews;

            return View(product);
        }
    }
}