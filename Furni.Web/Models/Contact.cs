using Furni.Web.Models.BaseEntities;
using System.ComponentModel.DataAnnotations;

namespace Furni.Web.Models
{
    public class Contact : BaseEntity
    {

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Subject { get; set; }

        [Required]
        public string Message { get; set; }
    }
}

