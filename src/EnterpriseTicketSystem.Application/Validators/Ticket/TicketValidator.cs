using EnterpriseTicketSystem.Domain.Entities; // حتما اضافه باشه
using FluentValidation;

namespace EnterpriseTicketSystem.Application.Validators.Tickets // توجه: تغییر به Tickets
{
    public class TicketValidator : AbstractValidator<Ticket>
    {
        public TicketValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("عنوان تیکت الزامی است")
                .MaximumLength(100).WithMessage("عنوان نمی‌تواند بیشتر از 100 کاراکتر باشد");

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("توضیحات الزامی است")
                .MaximumLength(1000).WithMessage("توضیحات نمی‌تواند بیشتر از 1000 کاراکتر باشد");
        }
    }
}
