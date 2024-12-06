namespace Service.Helpers.DTOs.Employee
{
    public class EmployeeDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime HireDate { get; set; }
        public double Salary { get; set; }
        public string DepartmentName { get; set; }
        public string Image { get; set; }
    }
}
