using FluentValidation;

namespace ePraksa.Application.Modules.Internships.Commands.Enable
{
    public class EnableInternshipCommandValidator : AbstractValidator<EnableInternshipCommand>
    {
        public EnableInternshipCommandValidator()
        {
            RuleFor(v => v.Id)
                .GreaterThan(0).WithMessage("Invalid Internship ID.");
        }
    }
}
