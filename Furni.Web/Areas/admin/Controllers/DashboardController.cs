using Microsoft.AspNetCore.Mvc;

namespace Furni.Web.Areas.admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
