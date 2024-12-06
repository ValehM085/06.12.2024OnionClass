using Service.Helpers.DTOs.Region;

namespace Service.Services.Interfaces
{
    public interface IRegionService
    {
        Task CreateAsync(RegionCreateDto region);
        Task DeleteAsync(int id);
        Task EditAsync(int id,RegionEditDto region);
        Task<ICollection<RegionDto>> GetAllAsync();
        Task<RegionDto> GetByIdAsync(int id);
    }
}
