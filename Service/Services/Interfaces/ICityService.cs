using Service.Helpers.DTOs.City;

namespace Service.Services.Interfaces
{
    public interface ICityService
    {
        Task CreateAsync(CityCreateDto city);
        Task DeleteAsync(int id);
        Task EditAsync(int id, CityEditDto city);
        Task<ICollection<CityDto>> GetAllAsync();
        Task<CityDto> GetByIdAsync(int id);
    }
}
