using Microsoft.AspNetCore.Identity;

namespace DpPortfolio.PortfolioDashboard.Models
{
    public class ApplicationUser : IdentityUser
    {
        //Future ke liye custom fields
        public string? FullName { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
