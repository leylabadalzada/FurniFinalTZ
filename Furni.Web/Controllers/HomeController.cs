using Microsoft.AspNetCore.Mvc;

namespace Furni.Web.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
