namespace CrudOpetaionRepositoryPattern.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string ? Name { get; set; }
        public string? Department { get; set; }
        public decimal Salary { get; set; }

        public List<Employee>? ListEmployee { get; set; }

    }
}
