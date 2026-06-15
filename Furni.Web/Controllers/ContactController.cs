using Furni.Web.Data;
using Furni.Web.DTOs.Email;
using Furni.Web.Models;
using Furni.Web.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Furni.Web.Controllers
{
    public class ContactController : Controller
    {
        private readonly AppDbContext _context;
        readonly IEmailService _emailService;

        public ContactController(AppDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(EmailDto dto)
        {
            if (!ModelState.IsValid) return View(dto);
            var contact = new Contact
            {
                Email = dto.Email,
                Message = dto.Subject,
                Name = dto.Firstname + dto.Lastname,
                Subject = dto.Subject,
            };

            await _context.AddAsync(contact);
            await _context.SaveChangesAsync();
            await _emailService.SendEmailAsync(dto.Email, dto.Subject, dto.Text);
            return RedirectToAction("Index", "Home");
        }
    }
}