using FluentValidation;
using TaskOneDraft.Models;

namespace TaskOneDraft.Validators
{
    public class ClaimsValidator : AbstractValidator<Claims>
    {
        public ClaimsValidator()
        {
            // Validation for Hours Worked
            RuleFor(x => x.HoursWorked)
                .InclusiveBetween(1, 200)
                .WithMessage("Hours worked must be between 1 and 200.");

            // Validation for Rate Per Hour
            RuleFor(x => x.RatePerHour)
                .InclusiveBetween(50, 1000)
                .WithMessage("Hourly rate must be between 50 and 1000.");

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
