using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SoftLanding.Models;
using SoftLanding.ViewModels.Account;
using System.Threading.Tasks;

namespace SoftLanding.Controllers
{
    public class AccountController(UserManager<AppUser> userManager,SignInManager<AppUser> signInManager,RoleManager<IdentityRole> roleManager) : Controller
    {
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterUIVM vm)
        {
            if(!ModelState.IsValid) return View(vm);
            AppUser user = new AppUser()
            {
                Email = vm.Email,
                UserName = vm.Username,
                Fullname = vm.Fullname
            };
            var result = await userManager.CreateAsync(user, vm.Password);
            if (!result.Succeeded)
            {
                foreach(var error in result.Errors)
                {
                    ModelState.AddModelError("", error.Description);
                }
                return View(vm);
            }
            await userManager.AddToRoleAsync(user, "Member");
            await signInManager.SignInAsync(user, false);
            return RedirectToAction("Index","Home");
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginUIVM vm)
        {
            var user = await userManager.FindByEmailAsync(vm.Email);
            if(user is null){
                ModelState.AddModelError("", "Username or Password is wrong");
                return View(vm);
            }
            var result = await signInManager.PasswordSignInAsync(user, vm.Password, false, false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError("", "Usernam or Password is wrong");
                return View(vm);
            }
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult> CreateRoles()
        {
            await roleManager.CreateAsync(new()
            {
                Name = "Admin"
            });
            await roleManager.CreateAsync(new()
            {
                Name = "Member"
            });
            return Ok("Created Role");
        }

        public async Task<IActionResult> Logout()
        {
            await signInManager.SignOutAsync();
            return RedirectToAction("Login");
        }
    }
}
