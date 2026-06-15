using Furni.Web.Data;
using Furni.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace Furni.Web.Controllers
{
    public class ContactController : Controller
    {
        private readonly AppDbContext _context;

        public ContactController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Contact contact)
        {
            if (ModelState.IsValid)
            {
                _context.Add(contact);
                _context.SaveChanges();

                ViewBag.Message = "Məlumat uğurla bazaya yazıldı!";
            }

            return View();
        }
    }
}