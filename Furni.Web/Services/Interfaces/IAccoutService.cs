using Furni.Web.DTOs.User;

namespace Furni.Web.Services.Interfaces
{
    public interface IAccoutService
    {
        Task<bool> RegisterAsync(RegisterDto dto);
        Task<bool> LoginAsync(LoginDto dto);
        Task LogoutAsync();
    }
}