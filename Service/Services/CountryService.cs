using AutoMapper;
using Domain.Entities;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Country;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepository _repo;
        private readonly IMapper _mapper;

        public CountryService(ICountryRepository repo,
                             IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }

        public async Task CreateAsync(CountryCreateDto country)
        {
            try
            {
                var findData = await _repo.GetWithExpression(x=>x.Name.ToLower().Trim().Contains(country.Name.ToLower().Trim()));
                if (findData != null) throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
                await _repo.CreateAsync(_mapper.Map<Country>(country));
            }
            catch (AlreadyCreatedException)
            {
                throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
            }
            catch (Exception)
            {
                throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            }
        }

        public async Task DeleteAsync(int id)
        {
            var existCountry = await _repo.GetByIdAsync(id);
            if (existCountry is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            await _repo.DeleteAsync(id);
        }

        public async Task EditAsync(int id, CountryEditDto country)
        {
            try
            {
                var existCountry = await _repo.GetByIdAsync(id);
                if (existCountry is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);

                if (country.Name == null) country.Name = existCountry.Name;
                if (country.Population == 0) country.Population = existCountry.Population;
                if (country.RegionId == 0) country.RegionId = existCountry.RegionId;
                _mapper.Map(country, existCountry);

                await _repo.EditAsync(existCountry);
            }
            catch (Exception)
            {
                throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            }
            
        }

        public async Task<ICollection<CountryDto>> GetAllAsync()
        {
            return _mapper.Map<ICollection<CountryDto>>(await _repo.GetAllAsync());
        }

        public async Task<CountryDto> GetByIdAsync(int id)
        {
            var existCountry = await _repo.GetByIdAsync(id);
            if (existCountry is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            return _mapper.Map<CountryDto>(await _repo.GetByIdAsync(id));
        }
    }
}
