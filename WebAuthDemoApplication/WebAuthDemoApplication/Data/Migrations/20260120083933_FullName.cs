using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WebAuthDemoApplication.Data.Migrations
{
    /// <inheritdoc />
    public partial class FullName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "FullName",
                table: "AspNetUsers",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[,]
                {
                    { "admin-role-id", "user-role-id", "Deepak", "DEEPAK" },
                    { "user-role-id", "user-role-id", "User", "USER" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "DisplayName", "Email", "EmailConfirmed", "FullName", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SecurityStamp", "TwoFactorEnabled", "UserName" },
                values: new object[,]
                {
                    { "admin-user-id", 0, "60b85edd-6e9b-4500-a7a9-34ad736b577d", null, "deepakjoshi2448@gmail.com", false, "Deepak Joshi", false, null, "DEEPAKJOSHI2448@EXAMPLE.COM", "DEEPAKJOSHI2448@EXAMPLE.COM", "AQAAAAIAAYagAAAAEIB8ALsaCYPOkVzH0Z6vEU7yh8phmYyih1bLn1bgPSjGVpbrHee6Vjk5/Dcm14AwoA==", null, false, "SEC-DEEPAK-1999", false, "deepakjoshi@gmail.com" },
                    { "normal-user-id", 0, "404bf06b-5467-43ce-84c5-96a3b198d0f6", null, "Joshiboy2448@example.com", false, "Normal User", false, null, null, "JOSHIBOY2448@EXAMPLE.COM", "AQAAAAIAAYagAAAAEISqdtGGqepfGyr2qUaTADkO+bATCiO7mvOzSJWsM4r0zf4ecs0PLIleiELo2O1+NQ==", null, false, "SEC-DEEPAK-1999", false, "Joshiboy2448@example.com" }
                });

            migrationBuilder.InsertData(
                table: "AspNetUserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[,]
                {
                    { "admin-role-id", "admin-user-id" },
                    { "user-role-id", "normal-user-id" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "admin-role-id", "admin-user-id" });

            migrationBuilder.DeleteData(
                table: "AspNetUserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { "user-role-id", "normal-user-id" });

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "admin-role-id");

            migrationBuilder.DeleteData(
                table: "AspNetRoles",
                keyColumn: "Id",
                keyValue: "user-role-id");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "admin-user-id");

            migrationBuilder.DeleteData(
                table: "AspNetUsers",
                keyColumn: "Id",
                keyValue: "normal-user-id");

            migrationBuilder.DropColumn(
                name: "FullName",
                table: "AspNetUsers");
        }
    }
}
