using AutoMapper;
using Domain.Entities;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.City;
using Service.Helpers.DTOs.Country;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class CityService : ICityService
    {
        private readonly ICityRepository _repo;
        private readonly IMapper _mapper;

        public CityService(ICityRepository repo,
                             IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task CreateAsync(CityCreateDto city)
        {
            try
            {
                var hasCity = await _repo.GetWithExpression(x=>x.Name.ToLower().Trim().Contains(city.Name.ToLower().Trim()));
                if (hasCity != null) throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
                await _repo.CreateAsync(_mapper.Map<City>(city));
            }
            catch (AlreadyCreatedException)
            {
                throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
            }
            catch(Exception) 
            {
                throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            }
        }

        public async Task DeleteAsync(int id)
        {
            var existCity = await _repo.GetByIdAsync(id);
            if (existCity is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            await _repo.DeleteAsync(id);
        }

        public async Task EditAsync(int id, CityEditDto city)
        {
            var existCity = await _repo.GetByIdAsync(id);
            if (existCity is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            if(city.Name == null) city.Name = existCity.Name;
            if(city.CountryId == 0) city.CountryId = existCity.CountryId;
            _mapper.Map(city, existCity);
            await _repo.EditAsync(existCity);
        }

        public async Task<ICollection<CityDto>> GetAllAsync()
        {
            return _mapper.Map<ICollection<CityDto>>(await _repo.GetAllAsync());
        }

        public async Task<CityDto> GetByIdAsync(int id)
        {
            var existCity = await _repo.GetByIdAsync(id);
            if (existCity is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            return _mapper.Map<CityDto>(await _repo.GetByIdAsync(id));
        }
    }
}
