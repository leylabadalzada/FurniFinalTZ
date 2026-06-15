using Microsoft.AspNetCore.Identity;

namespace Furni.Web.Models
{
    public class Role : IdentityRole<int>
    {
        public string Description { get; set; }
    }
}
