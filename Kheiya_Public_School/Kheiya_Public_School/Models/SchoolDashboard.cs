using System.Reflection;

namespace Kheiya_Public_School.Models
{
    public class SchoolDashboard
    {
        public string SchoolName { get; set; }
        public List<string> Notices { get; set; }
        public List<CardModel> Cards { get; set; }
    }
}
