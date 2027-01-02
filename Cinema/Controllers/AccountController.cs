using Cinema.Models;
using Cinema.Utility;
using Cinema.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.Threading.Tasks;

namespace Cinema.Controllers
{  //Register
   //Loging
   //Logout
    public class AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, RoleManager<IdentityRole> roleManager) : Controller 

    {
        private readonly UserManager<ApplicationUser> userManager = userManager;
        private readonly SignInManager<ApplicationUser> signInManager = signInManager;
        private readonly RoleManager<IdentityRole> roleManager = roleManager;

        public async Task<IActionResult> Register() // page 
        {
            if (roleManager.Roles.IsNullOrEmpty())
            {
                await roleManager.CreateAsync(new(SD.adminrole));
                await roleManager.CreateAsync(new(SD.Userrole));
            }

            return View();
        } //Regiter



        [HttpPost]
        [ValidateAntiForgeryToken]
        public  async Task <IActionResult> Register(ApplicationUserVm userVm) // Action
        {
            if (ModelState.IsValid)
            {
                ApplicationUser applicationUser = new()
                {
                    UserName = userVm.UserName,
                    Email = userVm.Email,
                    Address = userVm.Address

                };

                var Result = await userManager.CreateAsync(applicationUser ,userVm.Password);

                if (Result.Succeeded)
                {
                   await userManager.AddToRoleAsync(applicationUser, SD.Userrole); // for users 
                   await signInManager.SignInAsync(applicationUser, false); // for users 

                    return RedirectToAction("Index", "Home");
                }


                ModelState.AddModelError("Password", "Invalid password");
 
            }

            return View(userVm);
        } // Regiter


        public IActionResult Login()
        {
            return View();
        } //login

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginVm loginVM)
        {
            if (ModelState.IsValid)
            {
                var user = await userManager.FindByNameAsync(loginVM.UserName);

                if (user != null)
                {
                    var finalResult = await userManager.CheckPasswordAsync(user, loginVM.Password);

                    if (finalResult)
                    {
                        // Create ID
                        await signInManager.SignInAsync(user, loginVM.RemeberMe);
                        return RedirectToAction("Index", "Home");
                    }

                    // passwords incorrect
                    ModelState.AddModelError("Password", "invalid Password");
                }
                else
                {
                    // user not found
                    ModelState.AddModelError("UserName", "invalid user");
                }

            }
            return View(loginVM);
        } //login


        // Logout
        public IActionResult Logout()
        {
            signInManager.SignOutAsync();
            return RedirectToAction("Login", "Account");
        } //logout 



    }
}
