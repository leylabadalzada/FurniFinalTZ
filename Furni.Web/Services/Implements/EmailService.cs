using Furni.Web.Services.Interfaces;
using System.Net;
using System.Net.Mail;
using System.Security;
namespace Furni.Web.Services.Implements
{
    public class EmailService : IEmailService
    {
        private string toEmail;
        private SecureString? appPassword;

        public void SendEmailAsync(string fromEmail, string subject, string body)
        {
            var toEmail = "demofurnishop@gmail.com";
            var appPassword = "pxxv oapx ylyd gocf";

            MailMessage message = new MailMessage();
            message.From = new MailAddress(fromEmail);
            message.Subject = subject;
            message.Body = body;
            message.IsBodyHtml = true; // Mesajın içində HTML (rəng, link) ola bilsin deyə
            message.To.Add(toEmail);     // Metodun qəbul etdiyi 'fromEmail' dəyişəni
            // 2. POÇTALYONU ÇAĞIRIRIQ (SmtpClient məhz bura yazılır)
            using (SmtpClient smtpClient = new SmtpClient("smtp.gmail.com"))
            {
                // Poçtalyona Gmail-in ünvanını və qaydalarını deyirik
                smtpClient.Port = 587;
                smtpClient.EnableSsl = true;

                // Sənin Gmail hesabına giriş edir ki, icazəsi olsun
                smtpClient.Credentials = new NetworkCredential(fromEmail, appPassword);

                // VƏ MƏKTUBU GÖNDƏRİR
                smtpClient.SendMailAsync(message);
            }
        }

        Task IEmailService.SendEmailAsync(string Toemail, string subject, string body)
        {
            throw new NotImplementedException();
        }
    }
}
