using Microsoft.AspNetCore.Identity;

namespace WebAuthDemoApplication.Models
{
    public class ApplicationUser: IdentityUser
    {
        public string? DisplayName { get; set; }
        public string FullName { get; internal set; }
    }
}
