using FluentValidation;
using TaskOneDraft.Models;

namespace TaskOneDraft.Validators
{
    public class ClaimsValidator : AbstractValidator<Claims>
    {
        public ClaimsValidator()
        {
            // Ensure Claims Period Start is before End Date
            RuleFor(x => x.ClaimsPeriodStart)
                .LessThanOrEqualTo(x => x.ClaimsPeriodEnd)
                .WithMessage("Claims period start date must be before or equal to the end date.");

            // Validate non-empty description of work
            RuleFor(x => x.DescriptionOfWork)
                .NotEmpty()
                .WithMessage("Description of work is required.")
                .MaximumLength(500)
                .WithMessage("Description of work must not exceed 500 characters.");
        }
    }
}
