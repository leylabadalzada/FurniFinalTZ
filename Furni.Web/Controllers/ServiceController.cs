using Microsoft.AspNetCore.Mvc;

namespace Furni.Web.Controllers
{
    public class ServiceController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
