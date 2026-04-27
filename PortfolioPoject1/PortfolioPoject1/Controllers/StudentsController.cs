using Microsoft.AspNetCore.Mvc;
using PortfolioPoject1.Models;
using Dapper;
using System.Data;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Identity;

namespace PortfolioPoject1.Controllers
{
    public class StudentsController : Controller
    {
        private readonly string connstring;
        public StudentsController(IConfiguration configuration)
        {
            connstring = configuration.GetConnectionString("Default");
        }
        private IDbConnection CreateConnection() => new SqlConnection(connstring);
        public async Task<IActionResult> Index()
        {
            using var conn = CreateConnection();
            var sql = "SELECT * FROM tbl_student";
            var students = await conn.QueryAsync<Students>(sql);
            return View(students);
        }
        public IActionResult Details([FromRoute] int id)
        {
            Students std = new Students() { Id = id, Name = "Manjeet", Age = 44 };
            return View(std);
        }
        // [Route("deepak")]
        public IActionResult Search(string name, int age)
        {
            return View();
        }
        [HttpGet]
        public IActionResult Create()
        { 
            // SAVE THE STUDENT TO THE DATABASE ( NOT IMPLEMENTED HERE)
            // FOR NOW, JUST REDIRECT TO THE INDEX ACTION
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Students student)
        {
            ModelState.Remove("Id");
            if (!ModelState.IsValid)
            { 
                return View(student);
            }
            using var conn = CreateConnection();
            var sql = "INSERT INTO tbl_student (Name,Age) VALUES (@Name, @Age)";
            var result = await conn.ExecuteAsync(sql, student);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Save(List<string> subjects)
        {
            return View();
        }
    }
}
