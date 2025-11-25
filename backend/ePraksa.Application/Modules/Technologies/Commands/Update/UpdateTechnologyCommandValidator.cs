using FluentValidation;

namespace ePraksa.Application.Modules.Technologies.Commands.Update;

public sealed class UpdateTechnologyCommandValidator : AbstractValidator<UpdateTechnologyCommand>
{
    public UpdateTechnologyCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Technology ID must be greater than 0.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Technology name is required.");
    }
}
