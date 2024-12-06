namespace Service.Helpers.DTOs.Job
{
    public class JobDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public double MinSalary { get; set; }
        public double MaxSalary { get; set; }
    }
}
