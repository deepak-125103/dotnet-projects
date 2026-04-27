using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using WebAuthDemoApplication.Models;


namespace WebAuthDemoApplication.Data
{
    public class ApplicationDbContext 
        : IdentityDbContext<ApplicationUser>
    {
        private object AppUser;

        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        protected override void OnModelCreating(
            ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            // Customize the ASP.NET Identity model and override the defaults if needed.
            // For example, you can rename the ASP.NET Identity table names and more.
            // Add your customizations after calling base.OnModelCreating(builder);
            var adminRoleId = "admin-role-id";
            var userRoleId = "user-role-id";
            var adminUserId = "admin-user-id";
            var normalUserId = "normal-user-id";
            builder.Entity<IdentityRole>().HasData(
                new IdentityRole
                {
                    Id = adminRoleId,
                    Name = "Deepak",
                    NormalizedName = "DEEPAK",
                    ConcurrencyStamp = userRoleId
                },
                new IdentityRole
                {
                    Id = userRoleId,
                    Name = "User",
                    NormalizedName = "USER",
                    ConcurrencyStamp = userRoleId
                }
            );
            var hasher = new PasswordHasher<ApplicationUser>();
            ApplicationUser adminUser = new ApplicationUser
            {
                Id = adminUserId,
                UserName = "deepakjoshi@gmail.com",
                NormalizedUserName = "DEEPAKJOSHI2448@EXAMPLE.COM",
                Email = "deepakjoshi2448@gmail.com",
                NormalizedEmail = "DEEPAKJOSHI2448@EXAMPLE.COM",
                FullName = "Deepak Joshi",
                SecurityStamp = "SEC-DEEPAK-1999"
            };
            adminUser.PasswordHash = hasher.HashPassword(adminUser, "Deepak@1234");

            ApplicationUser normalUser = new ApplicationUser
            {
                Id = normalUserId,
                UserName = "Joshiboy2448@example.com",
                NormalizedUserName = "JOSHIBOY2448@EXAMPLE.COM",
                Email = "Joshiboy2448@example.com",
                FullName = "Normal User",
                SecurityStamp = "SEC-DEEPAK-1999"
            };
            normalUser.PasswordHash = hasher.HashPassword(normalUser, "Joshi@1234");
            builder.Entity<ApplicationUser>().HasData(
                adminUser,
                normalUser
            );
            //3) Seed UserRoles mapping
            builder.Entity<IdentityUserRole<string>>().HasData(
                new IdentityUserRole<string>
                {
                    RoleId = adminRoleId,
                    UserId = adminUserId
                },
                new IdentityUserRole<string>
                {
                    RoleId = userRoleId,
                    UserId = normalUserId
                }
            );
        }

    }
}
