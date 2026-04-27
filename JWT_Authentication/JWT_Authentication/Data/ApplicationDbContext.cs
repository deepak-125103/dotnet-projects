using Microsoft.AspNetCore.Identity.EntityFrameworkCore; // install Microsoft.AspNetCore.Identity.EntityFrameworkCore

namespace JWT_Authentication.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
    }
}
