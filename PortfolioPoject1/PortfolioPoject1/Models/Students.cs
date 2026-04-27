using System.ComponentModel.DataAnnotations;
namespace PortfolioPoject1.Models
{
    public class Students
    {
        [Required(ErrorMessage ="Id can not be blank")]
        public int Id { get; set; }

        [Required(ErrorMessage ="Name is required")]
        public string? Name { get; set; }

        [Range(1,120,ErrorMessage ="Age should be between 1-120")]
        public int? Age { get; set; }
        
    }
}
