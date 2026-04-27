using RestAPIsApplication.Model;

namespace RestAPIsApplication.Repos.Interface
{
    public interface IDepartmentRepo
    {
        Task<IEnumerable<Department>> GetDepartments();
        Task<Department> GetDepartment(int departmentId);
        Task<IEnumerable<Department>> Search(string dname);
        Task<Department>AddDepartment(Department department);
        Task<Department>UpdateDepartment(Department department);
        Task<Department> DeleleteDepartment(int departmentId);

    }
}
