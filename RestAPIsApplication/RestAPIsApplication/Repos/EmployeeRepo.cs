using Microsoft.EntityFrameworkCore;
using RestAPIsApplication.Model;
using RestAPIsApplication.Repos.Interface;
using System.Reflection.Metadata.Ecma335;

namespace RestAPIsApplication.Repos
{
    public class EmployeeRepo : IEmployeeRepo
    {
        public EmployeeRepo(AppDbContext appDbContext)
        {
            AppDbContext = appDbContext;
        }
        public AppDbContext AppDbContext { get; }

        public async Task<Employee> AddEmployee(Employee employee)
        {
            if (employee.Department != null)       
                AppDbContext.Entry(employee.Department).State = Microsoft.EntityFrameworkCore.EntityState.Unchanged;

            var result = await AppDbContext.Employees.AddAsync(employee);
            await AppDbContext.SaveChangesAsync();
            return result.Entity;
        }
        
        public async Task<Employee> DeleteEmployee(int employeeId)
        {
            var result = await AppDbContext.Employees.FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
            if (result != null)
            {
                AppDbContext.Employees.Remove(result);
                await AppDbContext.SaveChangesAsync();
                return result;
            }
            return null;
        }

        public async Task<Employee?> GetEmployee(int id)
        {
            return await AppDbContext.Employees.Include(e => e.Department).FirstOrDefaultAsync(e => e.EmployeeId == id);
        }
        public async Task<Employee?> GetEmployeeByEmail(string email)
        {
            return await AppDbContext.Employees.Include(e => e.Department).FirstOrDefaultAsync(e => e.Email == email);
        }

        public async Task<IEnumerable<Employee>> GetEmployees()
        {
            return await AppDbContext.Employees.Include(e => e.Department).ToListAsync();
        }
        public async Task<EmployeeDataresult> GetEmployees(int skip = 0, int take = 5, string orderBy = "EmployeeId")
        {
            var employees = await AppDbContext.Employees
                .OrderBy(e => EF.Property<object>(e, orderBy))
                .Skip(skip)
                .Take(take)
                .ToListAsync();

            EmployeeDataresult result = new EmployeeDataresult()
            {
                Employees = employees,
                Count = await AppDbContext.Employees.CountAsync()
            };
            return result;
        }
        public async Task<IEnumerable<Employee>> Search(string name, Gender? gender)
        { 
            var query = AppDbContext.Employees.Include(e => e.Department).AsQueryable();
            if (!string.IsNullOrWhiteSpace(name))
            { 
                query = query.Where(e=> e.FirstName.Contains(name) || e.LastName.Contains(name));
            }

            if (gender.HasValue)
            {
                query = query.Where(e => e.Gender == gender.Value);
            }
            return await query.ToListAsync();
        }
        public async Task<Employee?> UpdateEmployee(Employee employee)
        {
            var existingEmployee = await AppDbContext.Employees
                .FirstOrDefaultAsync(e => e.EmployeeId == employee.EmployeeId);

            if (existingEmployee != null)
                return null;

            existingEmployee.FirstName = employee.FirstName;
            existingEmployee.LastName = employee.LastName;
            existingEmployee.Email = employee.Email;
            existingEmployee.DateOfBirth = employee.DateOfBirth;
            existingEmployee.PhotoPath = employee.PhotoPath;
            existingEmployee.Gender = employee.Gender;

            if (employee.DepartmentId != 0)
            { 
                existingEmployee.DepartmentId = employee.DepartmentId;
            }

            await AppDbContext.SaveChangesAsync();
            return await GetEmployee(existingEmployee.EmployeeId);
        }
    }
}
