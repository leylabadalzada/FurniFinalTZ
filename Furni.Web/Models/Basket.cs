using Furni.Web.Models.BaseEntities;

namespace Furni.Web.Models

{
    public class Basket : BaseEntity
    {
        public int UserId { get; set; }
        public List<BasketItem> BasketItems { get; set; } = new();
        public AppUser User { get; set; } = null!;
    }
}
