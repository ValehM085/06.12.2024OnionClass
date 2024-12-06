using FluentValidation;
using Service.Helpers.DTOs.Account;

namespace Onion_Api.Helpers.Validators.Account
{
    public class SignUpDtoValidator : AbstractValidator<SignUpDto>
    {
        public SignUpDtoValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().WithMessage("FullName can not be empty"); 
            RuleFor(x => x.UserName).NotEmpty().WithMessage("FullName can not be empty"); 
            RuleFor(x => x.Email).NotEmpty().WithMessage("FullName can not be empty").EmailAddress().WithMessage("Wrong EmailFormat"); 
            RuleFor(x => x.Password).NotEmpty().WithMessage("Password can not be empty");
        }
    }
}
