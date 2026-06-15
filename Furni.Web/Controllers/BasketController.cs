using Furni.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text.Json;

namespace Furni.Web.Controllers
{
    public class BasketController : Controller
    {
        readonly IBasketService _basketService;

        public BasketController(IBasketService basketService)
        {
            _basketService = basketService;
        }

        public async Task<IActionResult> Index()
        {
            if (User.Identity.IsAuthenticated)
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                var items = await _basketService.GetBasketItemsAsync(userId);
                return View(items);
            }

            var sessionBasket = HttpContext.Session.GetString("basket");
            var basketItems = sessionBasket != null
                ? JsonSerializer.Deserialize<List<BasketItemDto>>(sessionBasket)
                : new List<BasketItemDto>();

            return View(basketItems);
        }

        public async Task<IActionResult> Add(int productId)
        {
            if (User.Identity.IsAuthenticated)
            {
                var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
                await _basketService.AddToBasketAsync(productId, userId);
                return RedirectToAction(nameof(Index));
            }

            // Login olmadan sessiyada saxla
            var product = await _basketService.GetProductByIdAsync(productId);

            var sessionBasket = HttpContext.Session.GetString("basket");
            var basketItems = sessionBasket != null
                ? System.Text.Json.JsonSerializer.Deserialize<List<BasketItemDto>>(sessionBasket)
                : new List<BasketItemDto>();

            basketItems.Add(new BasketItemDto
            {
                Id = productId,
                ProductName = product.Name,
                ProductPrice = product.Price,
                ProductImage = product.Image
            });

            HttpContext.Session.SetString("basket", System.Text.Json.JsonSerializer.Serialize(basketItems));
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Remove(int id)
        {
            if (User.Identity.IsAuthenticated)
            {
                await _basketService.RemoveFromBasketAsync(id);
            }
            else
            {
                var sessionBasket = HttpContext.Session.GetString("basket");
                var basketItems = sessionBasket != null
                    ? JsonSerializer.Deserialize<List<BasketItemDto>>(sessionBasket)
                    : new List<BasketItemDto>();
                var item = basketItems.FirstOrDefault(x => x.Id == id);
                if (item != null) basketItems.Remove(item);
                HttpContext.Session.SetString("basket", JsonSerializer.Serialize(basketItems));
            }
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Increase(int id)
        {
            if (User.Identity.IsAuthenticated)
            {
                await _basketService.IncreaseAsync(id);
                return RedirectToAction(nameof(Index));
            }
            var sessionBasket = HttpContext.Session.GetString("basket");
            var basketItems = sessionBasket != null
                ? JsonSerializer.Deserialize<List<BasketItemDto>>(sessionBasket)
                : new List<BasketItemDto>();
            var item = basketItems.FirstOrDefault(x => x.Id == id);
            if (item != null) item.Quantity++;
            HttpContext.Session.SetString("basket", JsonSerializer.Serialize(basketItems));
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Decrease(int id)
        {
            if (User.Identity.IsAuthenticated)
            {
                await _basketService.DecreaseAsync(id);
                return RedirectToAction(nameof(Index));
            }
            var sessionBasket = HttpContext.Session.GetString("basket");
            var basketItems = sessionBasket != null
                ? JsonSerializer.Deserialize<List<BasketItemDto>>(sessionBasket)
                : new List<BasketItemDto>();
            var item = basketItems.FirstOrDefault(x => x.Id == id);
            if (item != null && item.Quantity > 1) item.Quantity--;
            HttpContext.Session.SetString("basket", JsonSerializer.Serialize(basketItems));
            return RedirectToAction(nameof(Index));
        }
    }
}