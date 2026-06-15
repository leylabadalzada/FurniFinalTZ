using Furni.Web.DTOs.Products;
using Furni.Web.Models;
using Furni.Web.Repositories.Interfaces;
using Furni.Web.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Furni.Web.Services.Implements
{
    public class BasketService : IBasketService
    {
        readonly IGenericRepository<Basket> _basketRepo;
        readonly IGenericRepository<BasketItem> _basketItemRepo;
        readonly IGenericRepository<Product> _productRepo;

        public BasketService(
            IGenericRepository<Basket> basketRepo,
            IGenericRepository<BasketItem> basketItemRepo,
            IGenericRepository<Product> productRepo)
        {
            _basketRepo = basketRepo;
            _basketItemRepo = basketItemRepo;
            _productRepo = productRepo;
        }

        public async Task AddToBasketAsync(int productId, int userId)
        {
            var basket = await _basketRepo.GetWhereAsync(b => b.UserId == userId, true, "BasketItems");
            if (basket == null)
            {
                basket = new Basket { UserId = userId };
                await _basketRepo.AddAsync(basket);
                await _basketRepo.SaveAsync();
            }
            var item = new BasketItem { BasketId = basket.Id, ProductId = productId };
            await _basketItemRepo.AddAsync(item);
            await _basketItemRepo.SaveAsync();
        }

        public async Task<List<BasketItemDto>> GetBasketItemsAsync(int userId)
        {
            var basket = await _basketRepo.GetWhereAsync(b => b.UserId == userId, false, "BasketItems");
            if (basket == null) return new List<BasketItemDto>();
            return await _basketItemRepo
                .GetAllWhere(i => i.BasketId == basket.Id, false, "Product")
                .Select(i => new BasketItemDto
                {
                    Id = i.Id,
                    ProductName = i.Product.Name,
                    ProductPrice = i.Product.Price,
                    ProductImage = i.Product.Image,
                    Quantity = i.Quantity
                }).ToListAsync();
        }

        public async Task RemoveFromBasketAsync(int basketItemId)
        {
            var item = await _basketItemRepo.GetByIdAsync(basketItemId, true);
            if (item != null)
            {
                _basketItemRepo.Remove(item);
                await _basketItemRepo.SaveAsync();
            }
        }

        public async Task<ProductGetDto> GetProductByIdAsync(int id)
        {
            var product = await _productRepo.GetByIdAsync(id, false);
            return new ProductGetDto
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Image = product.Image
            };
        }

        public async Task IncreaseAsync(int basketItemId)
        {
            var item = await _basketItemRepo.GetByIdAsync(basketItemId, true);
            if (item != null)
            {
                item.Quantity++;
                _basketItemRepo.Update(item);
                await _basketItemRepo.SaveAsync();
            }
        }

        public async Task DecreaseAsync(int basketItemId)
        {
            var item = await _basketItemRepo.GetByIdAsync(basketItemId, true);
            if (item != null && item.Quantity > 1)
            {
                item.Quantity--;
                _basketItemRepo.Update(item);
                await _basketItemRepo.SaveAsync();
            }
        }
    }
}