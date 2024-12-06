using Service.Helpers.DTOs.Department;
using Service.Helpers.DTOs.Location;

namespace Service.Services.Interfaces
{
    public interface IDepartmentService
    {
        Task CreateAsync(DepartmentCreateDto department);
        Task DeleteAsync(int id);
        Task EditAsync(int id, DepartmentEditDto department);
        Task<ICollection<DepartmentDto>> GetAllAsync();
        Task<DepartmentDto> GetByIdAsync(int id);
    }
}
