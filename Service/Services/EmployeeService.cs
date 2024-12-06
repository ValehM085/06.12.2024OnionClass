using AutoMapper;
using Domain.Entities;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Employee;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _repo;
        private readonly IMapper _mapper;

        public EmployeeService(IEmployeeRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task CreateAsync(EmployeeCreateDto employeeDto)
        {
            var newEmployee = _mapper.Map<Employee>(employeeDto);
            await _repo.CreateAsync(newEmployee);
        }

        public async Task EditAsync(int id, EmployeeEditDto employeeDto)
        {
            var existingEmployee = await _repo.GetByIdAsync(id);
            if (existingEmployee == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            if(employeeDto.Name is null) employeeDto.Name = existingEmployee.Name;
            if(employeeDto.Surname is null) employeeDto.Surname = existingEmployee.Surname;
            if(employeeDto.Email is null) employeeDto.Email = existingEmployee.Email;
            if(employeeDto.Phone is null) employeeDto.Phone = existingEmployee.Phone;
            if(employeeDto.HireDate is null) employeeDto.HireDate = existingEmployee.HireDate;
            if(employeeDto.DepartmentId is null) employeeDto.DepartmentId = existingEmployee.DepartmentId;
            if(employeeDto.Salary is null) employeeDto.Salary = existingEmployee.Salary;
            _mapper.Map(employeeDto, existingEmployee);

            await _repo.EditAsync(existingEmployee);
        }

        public async Task DeleteAsync(int id)
        {
            var existingEmployee = await _repo.GetByIdAsync(id);
            if (existingEmployee == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            await _repo.DeleteAsync(id);
        }

        public async Task<ICollection<EmployeeDto>> GetAllAsync()
        {
            var employees = await _repo.GetAllAsync();
            return _mapper.Map<ICollection<EmployeeDto>>(employees);
        }

        public async Task<EmployeeDto> GetByIdAsync(int id)
        {
            var existingEmployee = await _repo.GetByIdAsync(id);
            if (existingEmployee == null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

            return _mapper.Map<EmployeeDto>(existingEmployee);
        }
    }
}
