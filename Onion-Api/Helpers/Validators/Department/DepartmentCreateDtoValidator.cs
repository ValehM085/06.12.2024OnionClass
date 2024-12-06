using FluentValidation;
using Service.Helpers.DTOs.Department;

namespace Onion_Api.Helpers.Validators.Department
{
    public class DepartmentCreateDtoValidator : AbstractValidator<DepartmentCreateDto>
    {
        public DepartmentCreateDtoValidator()
        {
            RuleFor(x=>x.Name).NotEmpty().NotNull().WithMessage("Name cannot be empty");
            RuleFor(x=>x.LocationId).NotEmpty().NotNull().WithMessage("LocationId cannot be empty");
        }
    }
}
