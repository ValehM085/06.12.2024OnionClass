using Microsoft.AspNetCore.Http;

namespace Service.Helpers.DTOs.Employee
{
    public class EmployeeEditDto
    {
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public DateTime? HireDate { get; set; }
        public double? Salary { get; set; }
        public int? DepartmentId { get; set; }

        public IFormFile? Image { get; set; }
    }
}
