using FluentValidation;

namespace ePraksa.Application.Modules.Technologies.Commands.Create;

public sealed class CreateTechnologyCommandValidator : AbstractValidator<CreateTechnologyCommand>
{
    public CreateTechnologyCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Technology name is required.");
    }
}
