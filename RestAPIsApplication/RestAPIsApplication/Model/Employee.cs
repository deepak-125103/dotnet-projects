using System;
using System.ComponentModel.DataAnnotations;

namespace RestAPIsApplication.Model
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        [Required]
        [MinLength(2, ErrorMessage = "FirstName must contains at least 2 charaters")]
        public string? FirstName { get; set; }
        [Required]
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public Gender Gender { get; set; }
        public int DepartmentId { get; set; } // Foreign Key
        public string ? PhotoPath { get; set; }
        public Department Department { get; set; } // Navigation Property
    }
}
