using Microsoft.AspNetCore.Mvc;
using System.Linq;
using EFCoreWebApp.Models;

namespace EFCoreWebApp.Controllers
{
    public class StudentsController : Controller
    {
        private readonly AppDbContext _cotxt;
        public StudentsController(AppDbContext cotxt)
        {
            _cotxt = cotxt;
        }
        public IActionResult Index()
        {
            var students = _cotxt.Students.ToList();
            return View(students);
        }
        public IActionResult Details(int id)
        {
            var student = _cotxt.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Student student)
        {
            ModelState.Remove("Id");

            if (ModelState.IsValid)
            {
                _cotxt.Students.Add(student);
                _cotxt.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(student);
        }
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = _cotxt.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost]
        public IActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                _cotxt.Students.Update(student);
                _cotxt.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(student);
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var student = _cotxt.Students.FirstOrDefault(s => s.Id == id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost]
        public IActionResult Delete(Student student)
        {
            _cotxt.Students.Remove(student);
            _cotxt.SaveChanges();
            return RedirectToAction("Index");
        }
    }

}
