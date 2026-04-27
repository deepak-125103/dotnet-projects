using System.Diagnostics;
using Microsoft.AspNetCore.DataProtection.Internal;
using Microsoft.AspNetCore.Mvc;
using PortfolioPoject1.Models;

namespace PortfolioPoject1.Controllers
{
    public class HomeController : Controller 
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            ViewData["Title"] = "Home Page";
            ViewData["Discription"] = "Official portfolio of Deepak Joshi showcasing ASP.NET Core, MVC, SQL, Bootstrap projects.;";
            ViewData["Keyword"] = "Home page, Official Portfolio";
            return View();
        }

        public IActionResult About()
        {
            ViewData["Title"] = "About Page";
            ViewData["Discription"] = "About, Get in touch with Deepak Joshi for ASP.NET Core MVC freelance or full-time opportunities.";
            ViewData["Keyword"] = "About page, Official Portfolio";
            return View();
        }

        public IActionResult Project()
        {
            ViewData["Title"] = "Projects Page";
            ViewData["Discription"] = "Projects, List of real-world ASP.NET Core MVC projects developed by Deepak Joshi.";
            ViewData["Keyword"] = "Project, Official Portfolio";
            return View();
        }

        public IActionResult Projectdetails()
        {
            ViewData["Title"] = "Projects Details";
            ViewData["Discription"] = "Project Details, List of real-world ASP.NET Core MVC projects developed by Deepak Joshi.";
            ViewData["Keyword"] = "Project Details , Official Portfolio";

            return View();
        }

        public IActionResult Blog()
        {
            ViewData["Title"] = "Blog";
            ViewData["Discription"] = "Blog, Technical blogs on ASP.NET Core, MVC, C#, Bootstrap, and web development.";
            ViewData["Keyword"] = "Blog page, Official Portfolio";

            return View();
        }

        public IActionResult Blogdetails()
        {
            ViewData["Title"] = "Blog Details";
            ViewData["Discription"] = "Blog Details, Blog DetailsTechnical blogs on ASP.NET Core, MVC, C#, Bootstrap, and web development.";
            ViewData["Keyword"] = "Blog Details page, Official Portfolio";
            return View();
        }

        public IActionResult Contact()
        {
            ViewData["Title"] = "Contact Page";
            ViewData["Discription"] = "Contact, Get in touch with Deepak Joshi for ASP.NET Core MVC freelance or full-time opportunities.";
            ViewData["Keyword"] = "Contact page, Official Portfolio";

            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
