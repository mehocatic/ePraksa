using FluentValidation;

namespace ePraksa.Application.Modules.StudentInternships.Commands.Update;

public sealed class UpdateStudentInternshipCommandValidator : AbstractValidator<UpdateStudentInternshipCommand>
{
    public UpdateStudentInternshipCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Application ID is required.");

        RuleFor(x => x.MotivationLetter)
            .NotEmpty().WithMessage("Motivation letter is required.")
            .MinimumLength(10).WithMessage("Motivation letter must be at least 10 characters long.");
    }
}
