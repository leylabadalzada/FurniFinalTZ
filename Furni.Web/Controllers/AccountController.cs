using Furni.Web.DTOs.User;
using Furni.Web.Models;
using Furni.Web.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Furni.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly RoleManager<Role> _roleManager;
        readonly IAccoutService _service; //bunu yazmisansa bir de burda yendien eyni seyleri yazmaga ehtiyac yoxdur.

        public AccountController(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager, IAccoutService service, RoleManager<Role> roleManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _service = service;
            _roleManager = roleManager;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid) return View(dto);
            var result = await _service.RegisterAsync(dto);

            //foreach (var error in result.Errors)
            //    ModelState.AddModelError("", error.Description);
            if (!result) return BadRequest();
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _service.LoginAsync(dto);
            if (!result) ModelState.AddModelError("", "Email və ya şifrə yanlışdır");
            return RedirectToAction("Index", "Home");
        }
        //buracan hamisi duzeldi. qaldi logout. sen daxil oldunsa, senin ad soyadin cixmalidir. Yeni, yeniden daxil ol ve qeydiyyat qalmir. amma ela yazmisan. xirda sehvler normaldi. ilk defedi ozun yazirsan. AFERIN! beyendim!
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public async Task CreateAdmin()
        {
            var admin = new AppUser
            {
                Id = 100,
                Email = "admin@gmail.com",
                FirstName = "Admin",
                LastName = "Admin 1",
                UserName = "admin123"
            };

            await _userManager.CreateAsync(admin, "Admin123@");
            await _userManager.AddToRoleAsync(admin, "Admin");
        }

        public async Task CreateRole()
        {
            await _roleManager.CreateAsync(new Role { Name = "Admin",Description = "" });
            await _roleManager.CreateAsync(new Role { Name = "User", Description="" });
        }
    }
}