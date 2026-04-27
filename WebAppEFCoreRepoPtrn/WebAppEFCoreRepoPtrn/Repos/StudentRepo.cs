using Microsoft.EntityFrameworkCore;
using WebAppEFCoreRepoPtrn.Models;
using WebAppEFCoreRepoPtrn.Repos.Interfaces;

namespace WebAppEFCoreRepoPtrn.Repos
{
    public class StudentRepo : IStudentRepo
    {
        private readonly AppDbContext _context;

        public StudentRepo(AppDbContext context)
        {
            _context = context;
        }
        
        public Task AddStudentAsync(Student student)
        {
            _context.Set<Student>().Add(student);
            return _context.SaveChangesAsync();
        }

        public Task DeleteStudentAsync(int id)
        {
            var student = _context.Students.FirstOrDefault(x => x.Id == id);
            if (student != null)
            {
                _context.Students.Remove(student);
                return _context.SaveChangesAsync();
            }
            return Task.CompletedTask;
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            return await _context.Students.ToListAsync();
        }

        public Task<Student?> GetStudentByIdAsync(int id)
        {
            var student = _context.Students.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(student);
        }

        public Task UpdateStudentAsync(Student student)
        {
            var existingStudent = _context.Students.FirstOrDefault(s => s.Id == student.Id);
            if (existingStudent != null)
            {
                existingStudent.Name = student.Name;
                existingStudent.Age = student.Age;
                return _context.SaveChangesAsync();
            }
            return Task.CompletedTask;
        }
    }
}
