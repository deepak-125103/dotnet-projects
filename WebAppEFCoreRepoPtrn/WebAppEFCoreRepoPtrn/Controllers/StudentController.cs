using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebAppEFCoreRepoPtrn.Controllers;
using WebAppEFCoreRepoPtrn.Models;
using WebAppEFCoreRepoPtrn.Repos;
using WebAppEFCoreRepoPtrn.Repos.Interfaces;

namespace WebAppEFCoreRepoPtrn.Controllers
{
    public class StudentController : Controller
    {
        private readonly IStudentRepo repo;

        public StudentController(IStudentRepo repo)
        {
            this.repo = repo;
        }
        public IActionResult Index()
        {
            List<Student> students = repo.GetAllStudentsAsync().Result.ToList();
            return View(students);
        }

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
                repo.AddStudentAsync(student).Wait();
                return RedirectToAction("Index");
            }
            return View(student);
        }
        [HttpGet]
        public async  Task<IActionResult> Edit(int id)
        {
            var student = await repo.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(Student student)
        {
            if (!ModelState.IsValid)
            {
                return View(student);
            }
            await repo.UpdateStudentAsync(student);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await repo.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
        [HttpPost,ActionName("Delete")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            await repo.DeleteStudentAsync(id);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var student = await repo.GetStudentByIdAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return View(student);
        }
    }
}
