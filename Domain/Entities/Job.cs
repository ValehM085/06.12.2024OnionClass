    using Domain.Common;

namespace Domain.Entities
{
    public class Job : BaseEntity
    {
        public string Title { get; set; }
        public double MinSalary { get; set; }
        public double MaxSalary { get; set; }
        public ICollection<JobHistory> JobHistories { get; set; }
    }
}
