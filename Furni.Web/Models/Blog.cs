using Furni.Web.Models.BaseEntities;


namespace Furni.Web.Models
{
    public class Blog : BaseEntity
    {
        public string Name { get; set; }
        public string Text { get; set; }
        public DateTime Postdate { get; set; }

        public string ImageUrl { get; set; }
        public string ImageName { get; set; }
    }
}
