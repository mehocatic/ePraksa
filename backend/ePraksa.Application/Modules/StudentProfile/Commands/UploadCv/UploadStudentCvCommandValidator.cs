using FluentValidation;

namespace ePraksa.Application.Modules.StudentProfile.Commands.UploadCv;

public sealed class UploadStudentCvCommandValidator : AbstractValidator<UploadStudentCvCommand>
{
    public UploadStudentCvCommandValidator()
    {
        RuleFor(x => x.FileStream)
            .NotNull().WithMessage("File is required.");
    }
}
