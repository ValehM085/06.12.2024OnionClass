using Service.Helpers.DTOs.Country;

namespace Service.Services.Interfaces
{
    public interface ICountryService
    {
        Task CreateAsync(CountryCreateDto country);
        Task DeleteAsync(int id);
        Task EditAsync(int id, CountryEditDto country);
        Task<ICollection<CountryDto>> GetAllAsync();
        Task<CountryDto> GetByIdAsync(int id);
    }
}
