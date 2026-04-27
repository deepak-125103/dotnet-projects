namespace RestAPIsApplication.Repos
{
    public class EmployeeDataresult
    {
        public IEnumerable<Model.Employee> Employees { get; set; }

        public int Count { get; set; }

     
        public int TotalRecords { get; set; }
    }
}