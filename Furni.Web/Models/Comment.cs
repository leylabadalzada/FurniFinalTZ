using Furni.Web.Models.BaseEntities;

namespace Furni.Web.Models
{
    public class Comment : BaseEntity
    {
        public int UserId { get; set; }
        public string Text { get; set; }
        public AppUser User { get; set; } = null!;
    }
}
