using Service.Helpers.DTOs.Employee;
using Service.Helpers.DTOs.JobHistory;

namespace Service.Services.Interfaces
{
    public interface IJobHistoryService
    {
        Task CreateAsync(JobHistoryCreateDto jobHistory);
        Task DeleteAsync(int id);
        Task EditAsync(int id, JobHistoryEditDto jobHistory);
        Task<ICollection<JobHistoryDto>> GetAllAsync();
        Task<JobHistoryDto> GetByIdAsync(int id);
    }
}
