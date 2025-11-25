using FluentValidation;

namespace ePraksa.Application.Modules.Internships.Commands.Disable
{
    public class DisableInternshipCommandValidator : AbstractValidator<DisableInternshipCommand>
    {
        public DisableInternshipCommandValidator()
        {
            RuleFor(v => v.Id)
                .GreaterThan(0).WithMessage("Invalid Internship ID.");
        }
    }
}
