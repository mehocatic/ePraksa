using FluentValidation;

namespace ePraksa.Application.Modules.StudentInternships.Commands.Create;

/// <summary>
/// FluentValidation validator for <see cref="CreateStudentInternshipCommand"/>.
/// </summary>
public sealed class CreateStudentInternshipCommandValidator : AbstractValidator<CreateStudentInternshipCommand>
{
    public CreateStudentInternshipCommandValidator()
    {
        RuleFor(x => x.InternshipId)
            .NotEmpty().WithMessage("Internship ID is required.");

        RuleFor(x => x.MotivationLetter)
            .NotEmpty().WithMessage("Motivation letter is required.")
            .MinimumLength(10).WithMessage("Motivation letter must be at least 10 characters long.");
    }
}
