using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Furni.Web.DTOs.User
{
    public class RegisterDto //bunu nie isletmirsen ki?
    {
        [MinLength(3)]
        public string UserName { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; }
        [PasswordPropertyText, Required, MinLength(8)]
        public string Password { get; set; }

        public string ConfirmPassword { get; set; }
        [Required, MinLength(3)]
        public string FirstName { get; set; }
        [MinLength(3)]
        public string LastName { get; set; }
        public IFormFile? Image { get; set; }
    }
}//ela. bu isimize yarayir. demeli, burada 7 property var. Ona uygun da input olmalidir.
