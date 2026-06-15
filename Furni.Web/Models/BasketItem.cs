using Furni.Web.Models.BaseEntities;

namespace Furni.Web.Models
{
    public class BasketItem : BaseEntity
    {
        public int BasketId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
        public Product Product { get; set; }
        public Basket Basket { get; set; } = null!;

    }
}
