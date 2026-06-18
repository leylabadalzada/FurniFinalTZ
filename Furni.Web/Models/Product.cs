using Furni.Web.Models.BaseEntities;
namespace Furni.Web.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }
        public List<BasketItem> BasketItems { get; set; } = new();
    }
}