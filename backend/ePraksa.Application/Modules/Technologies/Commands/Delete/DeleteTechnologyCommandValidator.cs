using FluentValidation;

namespace ePraksa.Application.Modules.Technologies.Commands.Delete;

public sealed class DeleteTechnologyCommandValidator : AbstractValidator<DeleteTechnologyCommand>
{
    public DeleteTechnologyCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Technology ID must be greater than 0.");
    }
}
