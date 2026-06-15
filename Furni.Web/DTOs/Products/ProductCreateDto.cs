namespace Furni.Web.DTOs.Products
{
    public class ProductCreateDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public IFormFile Image { get; set; } //string niye??????? dtoda IFORMFILE alinir. fule tipidir cunki!
    }
}//ilk dto-da olanlara baxirsan. Name, Price ve Image. Sonra gedirsen inputu aldigin yere, yeni
//product ucun olan create view icine.
//string ancaq db-de modelde olur. amma frontdan onu file kimi aliriq.
