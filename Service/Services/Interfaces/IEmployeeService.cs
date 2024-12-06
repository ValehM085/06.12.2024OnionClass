using Service.Helpers.DTOs.Employee;

namespace Service.Services.Interfaces
{
    public interface IEmployeeService
    {
        Task CreateAsync(EmployeeCreateDto employee);
        Task DeleteAsync(int id);
        Task EditAsync(int id, EmployeeEditDto employee);
        Task<ICollection<EmployeeDto>> GetAllAsync();
        Task<EmployeeDto> GetByIdAsync(int id);
    }
}
