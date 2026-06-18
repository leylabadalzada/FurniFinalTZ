using Furni.Web.DTOs.Products;
using Furni.Web.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Furni.Web.Areas.admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles ="Admin")]
    public class ProductController : Controller
    {
        readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _service.GetAll());
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProductCreateDto dto)
        {
            if (!ModelState.IsValid) //ela buradan ugurla kecdi. 2 property de dolu gelib.
            {
                return View(dto);
            }
            await _service.CreateAysnc(dto);
            return RedirectToAction(nameof(Index));
        }
        [HttpGet("category/edit/{id}")]
        public async Task<IActionResult> Edit([FromRoute] int id)
        {
            var getDto = await _service.GetSingleAsync(id);
            var updateDto = new ProductUpdateDto() { Name = getDto.Name, Id = id };
            return View(updateDto);
        }

        [HttpPost("category/edit/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, ProductUpdateDto dto)
        {
            if (!ModelState.IsValid)
            {
                return View(dto);
            }
            await _service.UpdateAsync(id, dto);
            return RedirectToAction(nameof(Index));
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int id)
        {
            if (!ModelState.IsValid)
            {
                return View();
            }
            await _service.RemoveAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}


