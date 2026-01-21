using ElectroAdminPanel.Models;
using ElectroAdminPanel.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;

namespace ElectroAdminPanel.Controllers
{
    public class AccountController : Controller
    {
        private SignInManager<AppUser> _signInManager { get; }
        private UserManager<AppUser> _userManager { get; }
        private RoleManager<IdentityRole> _roleManager { get; }
        public AccountController(SignInManager<AppUser>signInManager, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
         _userManager = userManager;
         _roleManager = roleManager;
         _signInManager = signInManager;
        }
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Register(RegisterVM user)
        {
            if(!ModelState.IsValid)
            {
                return View(user);
            }

            AppUser newUser = new AppUser
            {
                FullName = user.FullName,
                UserName=user.Username,
                Email = user.Email
            };

            var identityResult = await _userManager.CreateAsync(newUser, user.Password);
            if (!identityResult.Succeeded)
            {
                foreach (var err in identityResult.Errors) 
                {
                    ModelState.AddModelError("",err.Description);
                    return View(err);
                }

            }

            await _userManager.AddToRoleAsync(newUser, "Member");
            await _signInManager.SignInAsync(newUser,true);
            return RedirectToAction("Index","Home");


        }

        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        public async Task<IActionResult>CreateRole()
        {
            if(!await _roleManager.RoleExistsAsync("Admin"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (!await _roleManager.RoleExistsAsync("Member"))
            {
                await _roleManager.CreateAsync(new IdentityRole("Member"));
            }

            return Content("FIDDDD");
        } 
        public IActionResult Login()
        {
            return View(); 
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>Login(LoginVM user)
        {
            if(!ModelState.IsValid)
            {
                return View(user);
            }

            AppUser newUser = await _userManager.FindByEmailAsync(user.Email);

            if (newUser == null)
            {
                ModelState.AddModelError("", "Email or password incorret");
                return View(user);
            }

            var signResult = await _signInManager.PasswordSignInAsync(newUser,user.Password,true,true);
            if(signResult.IsLockedOut)
            {
                ModelState.AddModelError("", "Plase try again");
                return View(user);
            }

            if(!signResult.Succeeded)
            {
                ModelState.AddModelError("", "Email or password incorret");
                return View(user);
            }

            return RedirectToAction("Index", "Home");


        }

       
    }
}
