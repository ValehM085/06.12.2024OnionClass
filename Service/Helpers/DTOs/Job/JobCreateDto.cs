namespace Service.Helpers.DTOs.Job
{
    public class JobCreateDto
    {
        public string Title { get; set; }
        public double MinSalary { get; set; }
        public double MaxSalary { get; set; }
    }
}
