using AutoMapper;
using Domain.Entities;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Department;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class DepartmentService : IDepartmentService
    {
        private readonly IDepartmentRepository _repo;
        private readonly IMapper _mapper;

        public DepartmentService(IDepartmentRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task CreateAsync(DepartmentCreateDto department)
        {
            try
            {
                await _repo.CreateAsync(_mapper.Map<Department>(department));
            }
            catch (Exception)
            {
                throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            }
        }

        public async Task DeleteAsync(int id)
        {
            var existDepartment = await _repo.GetByIdAsync(id);
            if (existDepartment is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            await _repo.DeleteAsync(id);
        }

        public async Task EditAsync(int id, DepartmentEditDto department)
        {
            var existDepartment = await _repo.GetByIdAsync(id);
            if (existDepartment is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            if (department.Name == null) department.Name = existDepartment.Name;
            if (department.LocationId == 0) department.LocationId = existDepartment.LocationId;
            _mapper.Map(department, existDepartment);
            await _repo.EditAsync(existDepartment);
        }

        public async Task<ICollection<DepartmentDto>> GetAllAsync()
        {
            return _mapper.Map<ICollection<DepartmentDto>>(await _repo.GetAllAsync());
        }

        public async Task<DepartmentDto> GetByIdAsync(int id)
        {
            var existDepartment = await _repo.GetByIdAsync(id);
            if (existDepartment is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            return _mapper.Map<DepartmentDto>(existDepartment);
        }
    }
}
