using Furni.Web.DTOs.User;
using Furni.Web.Models;
using Furni.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Furni.Web.Services.Implements
{
    public class AccoutService : IAccoutService
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;

        public AccoutService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<bool> RegisterAsync(RegisterDto dto) //eger parametrde 2den artiq nese isteyirsense, onu dto-ya cixarmaq daha meslehetlidir.
        {
            var user = new AppUser
            {
                UserName = dto.UserName,
                Email = dto.Email,
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                ImageName = "",
                ImageUrl = ""
                //todo:imagename ve imageurl ucun extension lazimdir. Zeynebde o var. Ona gore merge edenden sonra duzeldecem bunu.
            };
            var result = await _userManager.CreateAsync(user, dto.Password);
            return result.Succeeded;
        }

        public async Task<bool> LoginAsync(LoginDto dto)
        {
            var result = await _signInManager.PasswordSignInAsync(dto.Email, dto.Password, dto.RememberMe, false);
            return result.Succeeded;
        }

        public async Task LogoutAsync()
        {
            await _signInManager.SignOutAsync();
        }
    }
}