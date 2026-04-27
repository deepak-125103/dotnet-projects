using Microsoft.EntityFrameworkCore;
using RestAPIsApplication.Model;
using RestAPIsApplication.Repos.Interface;

namespace RestAPIsApplication.Repos
{
    public class DepartmentRepo : IDepartmentRepo
    {
        public DepartmentRepo(AppDbContext appDbContext)
        {
            AppDbContext = appDbContext;
        }
        public AppDbContext AppDbContext { get;  }
        public async Task<Department> AddDepartment(Department department)
        {
            var result = await AppDbContext.Departments.AddAsync(department);
            await AppDbContext.SaveChangesAsync();
            return result.Entity;
        }

        public async Task<Department> DeleleteDepartment(int departmentId)
        {
            var result = await AppDbContext.Departments.FirstOrDefaultAsync(d => d.DepartmentId == departmentId);
            if (result != null)
            { 
                AppDbContext.Departments.Remove(result);
                await AppDbContext.SaveChangesAsync();
                return result;
            }
            return null;
        }

        public async Task<Department> GetDepartment(int departmentId)
        {
            var result = await AppDbContext.Departments.FirstOrDefaultAsync(d=>d.DepartmentId == departmentId);
            return result;
        }

        public async Task<IEnumerable<Department>> GetDepartments()
        {
            return await AppDbContext.Departments.ToListAsync();
        }

        public async Task<IEnumerable<Department>> Search(string dname)
        {
            IQueryable<Department> query = AppDbContext.Departments;
            if (!string.IsNullOrEmpty(dname))
            {
                query = query.Where(d => d.DepartmentName.Contains(dname));
            }    
            return await query.ToListAsync();
        }


        public async Task<Department> UpdateDepartment(Department department)
        {
            var result = await AppDbContext.Departments.FirstOrDefaultAsync(d => d.DepartmentId == department.DepartmentId);
            if (result != null)
            {
                result.DepartmentName = department.DepartmentName;
                await AppDbContext.SaveChangesAsync();
                return result;
            }
            return null; // last night
        }
    }
}
