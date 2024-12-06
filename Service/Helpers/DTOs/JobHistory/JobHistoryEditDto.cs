namespace Service.Helpers.DTOs.JobHistory
{
    public class JobHistoryEditDto
    {
        public int EmployeeId { get; set; }

        public int JobId { get; set; }
        public int DepartmentId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
