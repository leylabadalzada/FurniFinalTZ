using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace Furni.Web.Models
{
    public class AppUser : IdentityUser<int>
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public List<Comment> Comments { get; set; } = new();
        public List<Basket> Baskets { get; set; } = new();
        public string? ImageUrl { get; set; }
        public string ImageName { get; set; }
        [NotMapped] //hansi property ustunde bu yazilsa, db-ye getmeye qoymur.
        public string FullName { get { return $"{FirstName} {LastName}"; } } //buna deyer menimsetmirik. Sadece movcud olan ad soyadi cixarmasi ucundur. bunu db-ye de gondermirik. cunki, melumat tekrarligi olur.
    }
}
//demeli, ilk problem bu class-a User adi vermeyindi. Cunki, systemin terkibindeki User classi ile sehv salir 