using System.ComponentModel.DataAnnotations;

namespace Furni.Web.DTOs.Email
{
    public class EmailDto
    {
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public string Text { get; set; }
        public string Subject { get; set; }
    }
}
