using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using DpPortfolio.PortfolioDashboard.Models;

namespace DpPortfolio.PortfolioDashboard.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        public UsersController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        // 1️⃣ List users
        public IActionResult Index()
        {
            var users = _userManager.Users.ToList();
            return View(users);
        }

        // 2️⃣ Create FIRST ADMIN (ONE TIME)
        //[AllowAnonymous]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateFirstAdmin()
        {
            var email = "admin@site.com";
            var password = "Admin@123";

            var user = await _userManager.FindByEmailAsync(email);
            if (user == null)
            {
                var admin = new ApplicationUser
                {
                    UserName = email,
                    Email = email,
                    FullName = "Super Admin",
                    EmailConfirmed = true
                };

                await _userManager.CreateAsync(admin, password);
                await _userManager.AddToRoleAsync(admin, "Admin");
            }

            return Content("Admin Created");
        }
    }
}
