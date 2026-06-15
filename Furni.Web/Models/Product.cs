using Furni.Web.Models.BaseEntities;

namespace Furni.Web.Models
{
    public class Product : BaseEntity
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public int Id { get; set; }
        public string Image { get; set; } //bir dene image saxlamisiz. Ona gore bura link yerlesdirmeliyik.
        public List<BasketItem> BasketItems { get; set; } = new();
    }
}
