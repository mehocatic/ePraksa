using FluentValidation;

namespace ePraksa.Application.Modules.StudentProfile.Commands.Create;

public sealed class CreateStudentProfileCommandValidator : AbstractValidator<CreateStudentProfileCommand>
{
    public CreateStudentProfileCommandValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("User ID is required.");

        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.");
    }
}
