using AutoMapper;
using Domain.Entities;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Location;
using Service.Helpers.DTOs.Region;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class LocationService : ILocationService
    {
        private readonly ILocationRepository _repo;
        private readonly IMapper _mapper;

        public LocationService(ILocationRepository repo,
                             IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task CreateAsync(LocationCreateDto location)
        {
            try
            {
                await _repo.CreateAsync(_mapper.Map<Location>(location));
            }
            catch (Exception)
            {
                throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            }
        }

        public async Task DeleteAsync(int id)
        {
            var existLocation = await _repo.GetByIdAsync(id);
            if (existLocation is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            await _repo.DeleteAsync(id);
        }

        public async Task EditAsync(int id, LocationEditDto location)
        {
            var existLocation = await _repo.GetByIdAsync(id);
            if (existLocation is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            if(location.StreetAddress == null) location.StreetAddress = existLocation.StreetAddress;
            if(location.PostalCode == null) location.PostalCode = existLocation.PostalCode;
            if(location.CityId == 0) location.CityId = existLocation.CityId;
            _mapper.Map(location, existLocation);
            await _repo.EditAsync(existLocation);
        }

        public async Task<ICollection<LocationDto>> GetAllAsync()
        {
            return _mapper.Map<ICollection<LocationDto>>(await _repo.GetAllAsync());
        }

        public async Task<LocationDto> GetByIdAsync(int id)
        {
            var existLocation = await _repo.GetByIdAsync(id);
            if (existLocation is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            return _mapper.Map<LocationDto>(await _repo.GetByIdAsync(id));
        }
    }
}
