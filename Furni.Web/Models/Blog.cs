using Furni.Web.Models.BaseEntities;


namespace Furni.Web.Models
{
    public class Blog : BaseEntity
    {
        public string Name { get; set; }
        public int EmployeeId { get; set; }
        public DateTime Postdate { get; set; }
    }
}
