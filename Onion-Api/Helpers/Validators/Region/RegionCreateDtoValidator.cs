using FluentValidation;
using Service.Helpers.DTOs.Region;

namespace Onion_Api.Helpers.Validators.Region
{
    public class RegionCreateDtoValidator : AbstractValidator<RegionCreateDto>
    {
        public RegionCreateDtoValidator()
        {
            RuleFor(x => x.Name).NotEmpty().WithMessage("Name cannot be empty");
            RuleFor(x => x.Name).NotNull().WithMessage("Name cannot be null");
        }
    }
}
