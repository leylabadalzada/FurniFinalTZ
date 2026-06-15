using Furni.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Furni.Web.Controllers
{
    public class BlogController : Controller
    {
        readonly IBlogService _service;

        public BlogController(IBlogService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _service.GetAllAsync());
        }
    }
}
