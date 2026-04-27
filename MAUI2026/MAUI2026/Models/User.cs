using SQLite;

namespace MAUI2026.Models
{
    public class User
    {
        [PrimaryKey, AutoIncrement]
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Address { get; set; }
        public string Image { get; set; }
        public string Details { get; set; }
        public string Status { get; set; }
        public string Usertype { get; set; }

    }
}
