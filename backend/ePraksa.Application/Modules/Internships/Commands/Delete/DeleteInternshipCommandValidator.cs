using FluentValidation;

namespace ePraksa.Application.Modules.Internships.Commands.Delete;

public sealed class DeleteInternshipCommandValidator
    : AbstractValidator<DeleteInternshipCommand>
{
    public DeleteInternshipCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than 0.");
    }
}
