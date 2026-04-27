using Kheiya_Public_School.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Kheiya_Public_School.Controllers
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
            var model = new SchoolDashboard
            {

                SchoolName = "Khariya Public School",

                Notices = new List<string>
                {
                    "Holiday on 15th August",
                    "PTM on Tuesday",
                    "Exam starts from 1st September"
                },

            

            Cards = new List<CardModel>
            {
                new CardModel { Title = "Profile", Description = "Description for Card 1", Image = "/images/profile.png" },
                new CardModel { Title = "Homework", Description = "Description for Card 2", Image = "/images/homework.png" },
                new CardModel { Title = "Attendance", Description = "Description for Card 3", Image = "/images/attendance.png" },
                new CardModel { Title = "Exam", Description = "Description for Card 3", Image = "/images/exam.png" },
                new CardModel { Title = "Fees", Description = "Description for Card 3", Image = "/images/fees.png" },
                new CardModel { Title = "H-Work", Description = "Description for Card 3", Image = "/images/hwork.png" },
                new CardModel { Title = "Gallery", Description = "Description for Card 3", Image = "/images/gallery.png" },
                new CardModel { Title = "TimeTable", Description = "Description for Card 3", Image = "/images/timetable.png" },
                new CardModel { Title = "Leaves", Description = "Description for Card 3", Image = "/images/leaves.png" },
                new CardModel { Title = "Notice", Description = "Description for Card 3", Image = "/images/notice.png" },
                new CardModel { Title = "Calender", Description = "Description for Card 3", Image = "/images/calender.png" },
                new CardModel { Title = "Datesheet", Description = "Description for Card 3", Image = "/images/datesheet.png" },
                
            }
         };
            return View(model);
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
