using AutoMapper;
using Domain.Entities;
using Repository.Data;
using Repository.Exceptions;
using Repository.Repositories.Interfaces;
using Service.Helpers.DTOs.Region;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class RegionService : IRegionService
    {
        private readonly IRegionRepository _repo;
        private readonly IMapper _mapper;

        public RegionService(IRegionRepository repo,
                             IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task CreateAsync(RegionCreateDto region)
        {
            try
            {
                var findData = await _repo.GetWithExpression(x=>x.Name.ToLower().Trim().Contains(region.Name.ToLower().Trim()));
                if (findData != null) throw new AlreadyCreatedException(ExceptionMessages.AlreadyCreatedMessage);
                await _repo.CreateAsync(_mapper.Map<Region>(region));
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
            var existRegion = await _repo.GetByIdAsync(id);
            if (existRegion is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            await _repo.DeleteAsync(id);
        }

        public async Task EditAsync(int id, RegionEditDto region)
        {
            var existRegion = await _repo.GetByIdAsync(id);
            if (existRegion is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            _mapper.Map(region,existRegion);
            await _repo.EditAsync(existRegion);
        }

        public async Task<ICollection<RegionDto>> GetAllAsync()
        {
            return _mapper.Map<ICollection<RegionDto>>(await _repo.GetAllAsync());
        }

        public async Task<RegionDto> GetByIdAsync(int id)
        {
            var existRegion = await _repo.GetByIdAsync(id);
            if (existRegion is null) throw new NotFoundException(ExceptionMessages.NotFoundMessage);
            return _mapper.Map<RegionDto>(await _repo.GetByIdAsync(id));
        }
    }
}
