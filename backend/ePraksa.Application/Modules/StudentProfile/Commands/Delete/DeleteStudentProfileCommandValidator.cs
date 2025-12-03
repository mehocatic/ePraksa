using FluentValidation;

namespace ePraksa.Application.Modules.StudentProfile.Commands.Delete;

public sealed class DeleteStudentProfileCommandValidator
    : AbstractValidator<DeleteStudentProfileCommand>
{
    public DeleteStudentProfileCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than 0.");
    }
}
