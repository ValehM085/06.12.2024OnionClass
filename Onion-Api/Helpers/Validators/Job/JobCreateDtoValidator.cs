using FluentValidation;
using Service.Helpers.DTOs.Job;

namespace Onion_Api.Helpers.Validators.Job
{
    public class JobCreateDtoValidator : AbstractValidator<JobCreateDto>
    {
        public JobCreateDtoValidator()
        {
            RuleFor(x=>x.Title).NotEmpty().NotNull().WithMessage("Title cannot be empty");
            RuleFor(x=>x.MinSalary).NotEmpty().NotNull().WithMessage("MinSalary cannot be empty");
            RuleFor(x=>x.MaxSalary).NotEmpty().NotNull().WithMessage("MaxSalary cannot be empty");
        }
    }
}
