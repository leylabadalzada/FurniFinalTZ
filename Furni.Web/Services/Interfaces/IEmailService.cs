namespace Furni.Web.Services.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string Toemail, string subject, string body);
    }
}
