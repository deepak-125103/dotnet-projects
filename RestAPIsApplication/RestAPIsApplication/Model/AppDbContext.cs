using Microsoft.EntityFrameworkCore;
namespace RestAPIsApplication.Model
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // data seeding
            Department d1 = new Department() { DepartmentId = 1, DepartmentName = ".Net" };
            Department d2 = new Department() { DepartmentId = 2, DepartmentName = "HR" };

            modelBuilder.Entity<Department>().HasData(d1);
            modelBuilder.Entity<Department>().HasData(d2);

            Employee e1 = new Employee()
            {
                EmployeeId = 1,
                FirstName = "Deepak",
                LastName = "Joshi",
                Email = "deepak@example.com",
                DateOfBirth = new DateTime(1999, 2, 19),
                Gender = Gender.Male,
                DepartmentId = 1,
                PhotoPath = "images/deepak.jpg"
            };
            Employee e2 = new Employee()
            {
                EmployeeId = 2,
                FirstName = "Priya",
                LastName = "Sharma",
                Email = "PriyaSharma@example.com",
                DateOfBirth = new DateTime(1999, 1, 3),
                Gender = Gender.Female,
                DepartmentId = 2,

            };
            Employee e3 = new Employee()
            {
                EmployeeId = 1003,
                FirstName = "Aadi",
                LastName = "Kumar",
                Email = "rvinod@sircltech.com",
                DateOfBirth = new DateTime(1982, 05, 07),
                Gender = Gender.Male,
                PhotoPath = "/images/vinod.jpg",
                DepartmentId = 3
            };
            Employee e4 = new Employee()
            {
                EmployeeId = 1004,
                FirstName = "Rishi",
                LastName = "Raj",
                Email = "rishi@sircltech.com",
                DateOfBirth = new DateTime(1988, 01, 01),
                Gender = Gender.Male,
                PhotoPath = "/images/rishi.jpg",
                DepartmentId = 4
            };
            modelBuilder.Entity<Employee>().HasData(e1);
            modelBuilder.Entity<Employee>().HasData(e2);
            modelBuilder.Entity<Employee>().HasData(e3);
            modelBuilder.Entity<Employee>().HasData(e4);

        }
    }
}
