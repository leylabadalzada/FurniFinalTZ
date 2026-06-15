using Furni.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Furni.Web.Controllers
{
    public class ShopController : Controller
    {
        readonly IProductService _service;
public ShopController(IProductService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            return View(await _service.GetAll());
        }
    }
}
