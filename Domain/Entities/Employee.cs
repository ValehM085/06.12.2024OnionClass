using Domain.Common;

namespace Domain.Entities
{
    public class Employee : BaseEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public DateTime HireDate { get; set; }
        public double Salary { get; set; }
        public int DepartmentId { get; set; }
        public string Image { get; set; }

        public Department Department { get; set; }
        public ICollection<JobHistory> JobHistories { get; set; }
    }
}
