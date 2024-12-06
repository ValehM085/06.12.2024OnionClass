using AutoMapper;
using Domain.Entities;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Department;
using Service.Helpers.DTOs.Job;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class JobService : IJobService
    {
        private readonly IJobRepository _repo;
        private readonly IMapper _mapper;

        public JobService(IJobRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }


        public async Task CreateAsync(JobCreateDto job)
        {
            try
            {
                await _repo.CreateAsync(_mapper.Map<Job>(job));
            }
            catch (Exception)
            {
                throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            }
        }

        public async Task DeleteAsync(int id)
        {
            var existJob = await _repo.GetByIdAsync(id);
            if (existJob is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            await _repo.DeleteAsync(id);
        }

        public async Task EditAsync(int id, JobEditDto job)
        {
            var existJob = await _repo.GetByIdAsync(id);
            if (existJob is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            if (job.Title == null) job.Title = existJob.Title;
            if (job.MinSalary == 0) job.MinSalary = existJob.MinSalary;
            if (job.MaxSalary == 0) job.MaxSalary = existJob.MaxSalary;
            _mapper.Map(job, existJob);
            await _repo.EditAsync(existJob);
        }

        public async Task<ICollection<JobDto>> GetAllAsync()
        {
            return _mapper.Map<ICollection<JobDto>>(await _repo.GetAllAsync());
        }

        public async Task<JobDto> GetByIdAsync(int id)
        {
            var existJob = await _repo.GetByIdAsync(id);
            if (existJob is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            return _mapper.Map<JobDto>(existJob);
        }
    }
}
