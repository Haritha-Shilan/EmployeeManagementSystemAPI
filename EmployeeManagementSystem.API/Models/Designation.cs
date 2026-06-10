namespace EmployeeManagementSystem.API.Models
{
    public class Designation
    {
        public int DesignationId { get; set; }

        public string DesignationName { get; set; }

        public ICollection<Employee> Employees { get; set; }

        public override string ToString() => $"{DesignationId}-{DesignationName}";
    }
}
