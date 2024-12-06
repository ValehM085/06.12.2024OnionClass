using AutoMapper;
using Domain.Entities;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Employee;
using Service.Helpers.DTOs.JobHistory;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class JobHistoryService : IJobHistoryService
    {
        private readonly IJobHistoryRepository _repo;
        private readonly IMapper _mapper;

        public JobHistoryService(IJobHistoryRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task CreateAsync(JobHistoryCreateDto jobHistory)
        {
            var newJobHistory = _mapper.Map<JobHistory>(jobHistory);
            await _repo.CreateAsync(newJobHistory);
        }

        public async Task EditAsync(int id, JobHistoryEditDto jobHistory)
        {
            var existingJobHistory = await _repo.GetByIdAsync(id);
            if (existingJobHistory == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            _mapper.Map(jobHistory, existingJobHistory);

            await _repo.EditAsync(existingJobHistory);
        }

        public async Task DeleteAsync(int id)
        {
            var existingJobHistory = await _repo.GetByIdAsync(id);
            if (existingJobHistory == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            await _repo.DeleteAsync(id);
        }

        public async Task<ICollection<JobHistoryDto>> GetAllAsync()
        {
            var jobHistories = await _repo.GetAllAsync();
            return _mapper.Map<ICollection<JobHistoryDto>>(jobHistories);
        }

        public async Task<JobHistoryDto> GetByIdAsync(int id)
        {
            var existingJobHistory = await _repo.GetByIdAsync(id);
            if (existingJobHistory == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            return _mapper.Map<JobHistoryDto>(existingJobHistory);
        }
    }
}
