using Microsoft.AspNetCore.Mvc;

namespace Furni.Web.Controllers
{
    public class BlogController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
