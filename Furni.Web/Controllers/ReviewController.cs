using Furni.Web.Data;
using Furni.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Furni.Web.Controllers
{
    public class ReviewController : Controller
    {
        private readonly AppDbContext _context;

        public ReviewController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost]
        public async Task<IActionResult> Create(string name, string text, int rating, int productId)
        {
            var review = new Review
            {
                Name = name,
                Text = text,
                Rating = rating,
                ProductId = productId  // 👈 əlavə edin
            };
            await _context.Reviews.AddAsync(review);
            await _context.SaveChangesAsync();
            return RedirectToAction("Detail", "Shop", new { id = productId });// 👈 məhsula qayıt
        }
    }
}