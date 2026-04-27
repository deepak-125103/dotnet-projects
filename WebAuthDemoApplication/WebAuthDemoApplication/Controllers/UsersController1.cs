using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace WebAuthDemoApplication.Controllers
{ 
    [Authorize(Roles = "Admin")]
    public class UsersController1 : Controller
    {
       
        public IActionResult Index()
        {
            return View();
        }
    }
}
