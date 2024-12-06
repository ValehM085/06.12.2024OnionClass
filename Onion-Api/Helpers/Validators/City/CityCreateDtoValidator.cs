using FluentValidation;
using Service.Helpers.DTOs.City;

namespace Onion_Api.Helpers.Validators.City
{
    public class CityCreateDtoValidator : AbstractValidator<CityCreateDto>
    {
        public CityCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name cannot be empty");
            RuleFor(x => x.Name).NotNull().WithMessage("Name cannot be null");
            RuleFor(x => x.CountryId).NotEmpty().WithMessage("CountryId cannot be empty");
            RuleFor(x => x.CountryId).NotNull().WithMessage("CountryId cannot be null");
        }
    }
}
