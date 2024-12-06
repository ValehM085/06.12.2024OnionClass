using Service.Helpers.DTOs.Location;
using Service.Helpers.DTOs.Region;

namespace Service.Services.Interfaces
{
    public interface ILocationService
    {
        Task CreateAsync(LocationCreateDto location);
        Task DeleteAsync(int id);
        Task EditAsync(int id, LocationEditDto location);
        Task<ICollection<LocationDto>> GetAllAsync();
        Task<LocationDto> GetByIdAsync(int id);
    }
}
