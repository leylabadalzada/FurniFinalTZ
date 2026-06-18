using Furni.Web.Models.BaseEntities;

namespace Furni.Web.Models
{
    public class Review : BaseEntity
    {
        public string Name { get; set; }
        public string Text { get; set; }
        public int Rating { get; set; }
        public int ProductId { get; set; }
    }
}