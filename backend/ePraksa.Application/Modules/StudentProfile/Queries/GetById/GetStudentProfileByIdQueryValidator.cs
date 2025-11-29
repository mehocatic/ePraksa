using ePraksa.Application.Modules.StudentProfile.Queries.GetById;
using FluentValidation;

namespace ePraksa.Application.Modules.StudentProfile.Queries.GetById;

public sealed class GetStudentProfileByIdQueryValidator : AbstractValidator<GetStudentProfileByIdQuery>
{
    public GetStudentProfileByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Invalid Student Profile ID.");
    }
}
