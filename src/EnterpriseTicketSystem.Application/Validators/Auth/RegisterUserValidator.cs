using EnterpriseTicketSystem.Application.DTOs.Auth;
using FluentValidation;
using EnterpriseTicketSystem.Domain.Entities;
namespace EnterpriseTicketSystem.Application.Validators.Auth
{
    public class RegisterUserValidator : AbstractValidator<RegisterUserDto>
    {
        public RegisterUserValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("نام و نام خانوادگی الزامی است")
                .MaximumLength(50).WithMessage("نام و نام خانوادگی نمی‌تواند بیشتر از 50 کاراکتر باشد");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("ایمیل الزامی است")
                .EmailAddress().WithMessage("ایمیل معتبر نیست");

            RuleFor(x => x.Password)
                .NotEmpty().WithMessage("رمز عبور الزامی است")
                .MinimumLength(6).WithMessage("رمز عبور حداقل 6 کاراکتر باشد");

            RuleFor(x => x.Role)
                .IsInEnum().WithMessage("نقش نامعتبر است"); // اگه از enum استفاده می‌کنیم
        }
    }
}
