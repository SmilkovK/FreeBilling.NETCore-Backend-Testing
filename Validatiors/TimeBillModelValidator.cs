using FluentValidation;
using FreeBilling_PluralSight._10_.Models;

namespace FreeBilling_PluralSight._10_.Validatiors
{
    public class TimeBillModelValidator : AbstractValidator<TimeBillModel>
    {
        public TimeBillModelValidator()
        {
            RuleFor(x => x.CustomerId).NotEmpty();
            RuleFor(x => x.EmployeeId).NotEmpty();

            RuleFor(x => x.BillingRate).GreaterThan(0).InclusiveBetween(50.0, 300.0);

            RuleFor(x => x.Hours).InclusiveBetween(1.0, 15.0);

            RuleFor(x => x.WorkPerformed).NotEmpty().MaximumLength(500);
        }
    }
}
