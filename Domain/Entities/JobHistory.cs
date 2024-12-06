using Domain.Common;

namespace Domain.Entities
{
    public class JobHistory : BaseEntity
    {
        public int? EmployeeId { get; set; }
        public Employee Employee { get; set; }
        public int? JobId { get; set; }
        public Job Job { get; set; }
        public int? DepartmentId { get; set; }
        public Department Department { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

}
