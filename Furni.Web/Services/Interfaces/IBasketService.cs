using Furni.Web.DTOs.Products;

namespace Furni.Web.Services.Interfaces
{
    public interface IBasketService
    {
        Task AddToBasketAsync(int productId, int userId);
        Task<List<BasketItemDto>> GetBasketItemsAsync(int userId);
        Task RemoveFromBasketAsync(int basketItemId);
        Task<ProductGetDto> GetProductByIdAsync(int id);
        Task IncreaseAsync(int basketItemId);
        Task DecreaseAsync(int basketItemId);
    }

    public class BasketItemDto
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public decimal ProductPrice { get; set; }
        public string ProductImage { get; set; }
        public int Quantity { get; set; } = 1;
    }
}