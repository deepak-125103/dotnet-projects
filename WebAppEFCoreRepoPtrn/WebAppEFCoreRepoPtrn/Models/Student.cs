using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAppEFCoreRepoPtrn.Models
{
    [Table("Students")]
    public class Student
    {
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        public int Age { get; set; }

        [StringLength(15)]
        public string? PhoneNumber { get; set; }
        public int? CourseId { get; set; }
        public Course? Course { get; set; }
    }
}
