using Service.Helpers.DTOs.Department;
using Service.Helpers.DTOs.Job;

namespace Service.Services.Interfaces
{
    public interface IJobService
    {
        Task CreateAsync(JobCreateDto job);
        Task DeleteAsync(int id);
        Task EditAsync(int id, JobEditDto job);
        Task<ICollection<JobDto>> GetAllAsync();
        Task<JobDto> GetByIdAsync(int id);
    }
}
