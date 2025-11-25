using FluentValidation;

namespace ePraksa.Application.Modules.Technologies.Queries.GetById;

public sealed class GetTechnologyByIdQueryValidator : AbstractValidator<GetTechnologyByIdQuery>
{
    public GetTechnologyByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Technology ID must be greater than 0.");
    }
}
