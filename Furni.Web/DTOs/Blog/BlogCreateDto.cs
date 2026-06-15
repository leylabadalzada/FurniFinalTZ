namespace Furni.Web.DTOs.Blog
{
    public class BlogCreateDto
    {
        public string Name { get; set; }
        public string Text { get; set; }
        public IFormFile Image { get; set; }
    
    }
}
