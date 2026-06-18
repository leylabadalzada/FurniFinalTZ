using Furni.Web.Data;
using Furni.Web.DTOs.Email;
using Furni.Web.Models;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Furni.Web.Controllers
{
    public class ContactController : Controller
    {
        private readonly AppDbContext _context;
        private readonly EmailSettings _emailSettings;

        public ContactController(AppDbContext context, IOptions<EmailSettings> emailSettings)
        {
            _context = context;
            _emailSettings = emailSettings.Value;
        }

        [HttpGet]
        public IActionResult Index()
        {
            var reviews = _context.Reviews.OrderByDescending(r => r.Id).ToList();
            ViewBag.Reviews = reviews;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Index(EmailDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            // Verilənlər bazasına yaz
            var contact = new Contact
            {
                Email = dto.Email,
                Name = dto.Firstname + " " + dto.Lastname,
                Subject = dto.Subject,
                Message = dto.Text
            };
            await _context.AddAsync(contact);
            await _context.SaveChangesAsync();

            // Email göndər
            var email = new MimeMessage();
            email.From.Add(MailboxAddress.Parse(_emailSettings.SenderEmail));
            email.To.Add(MailboxAddress.Parse(_emailSettings.SenderEmail));
            email.Subject = $"Yeni mesaj: {dto.Subject}";
            email.Body = new TextPart("plain")
            {
                Text = $"Ad: {dto.Firstname} {dto.Lastname}\nEmail: {dto.Email}\n\nMesaj:\n{dto.Text}"
            };

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(_emailSettings.SmtpHost, _emailSettings.SmtpPort, SecureSocketOptions.Auto);
            await smtp.AuthenticateAsync(_emailSettings.SenderEmail, _emailSettings.SenderPassword);
            await smtp.SendAsync(email);
            await smtp.DisconnectAsync(true);

            return RedirectToAction("Index", "Home");
        }
    }
}