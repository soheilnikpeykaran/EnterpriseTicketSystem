using EnterpriseTicketSystem.Application.DTOs.Auth;
using FluentValidation;
using EnterpriseTicketSystem.Domain.Entities;
using EnterpriseTicketSystem.Infrastructure.Logging; 

namespace EnterpriseTicketSystem.Application.Validators.Auth
{
    public class LoginValidator : AbstractValidator<LoginDto>
    {
        public LoginValidator()
        {
            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("ایمیل الزامی است")
                .EmailAddress().WithMessage("ایمیل معتبر نیست");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("رمز عبور الزامی است");
        }
    }
}
