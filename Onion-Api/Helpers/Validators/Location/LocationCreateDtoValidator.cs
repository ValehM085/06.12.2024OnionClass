using FluentValidation;
using Service.Helpers.DTOs.Location;

namespace Onion_Api.Helpers.Validators.Location
{
    public class LocationCreateDtoValidator : AbstractValidator<LocationCreateDto>
    {
        public LocationCreateDtoValidator()
        {
            RuleFor(x=>x.StreetAddress).NotNull().NotEmpty().WithMessage("Street Address cannot be empty"); 
            RuleFor(x=>x.PostalCode).NotNull().NotEmpty().WithMessage("Postal Code cannot be empty"); 
            RuleFor(x=>x.CityId).NotNull().NotEmpty().WithMessage("CityId cannot be empty"); 
        }
    }
}
