using FluentValidation;
using Service.Helpers.DTOs.Country;

namespace Onion_Api.Helpers.Validators.Country
{
    public class CountryCreateDtoValidator : AbstractValidator<CountryCreateDto>
    {
        public CountryCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name cannot be empty");
            RuleFor(x => x.Name).NotNull().WithMessage("Name cannot be null");
            RuleFor(x => x.Population).NotNull().WithMessage("Population cannot be null");
            RuleFor(x => x.Population).NotEmpty().WithMessage("Population cannot be empty");
            RuleFor(x => x.RegionId).NotEmpty().WithMessage("RegionId cannot be empty");
            RuleFor(x => x.RegionId).NotNull().WithMessage("RegionId cannot be null");
        }
    }
}
