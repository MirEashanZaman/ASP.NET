namespace API.Dtos
{
    public class EmployeeManualDto
    {
        public int EmployeeId { get; set; }

        public string FullName { get; set; } = null!;

        public string Designation { get; set; } = null!;

        public decimal Salary { get; set; }

        public int DepartmentId { get; set; }

        public string DepartmentName { get; set; } = null!;
    }
}
