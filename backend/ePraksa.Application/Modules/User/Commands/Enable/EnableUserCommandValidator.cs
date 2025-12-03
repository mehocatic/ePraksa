using ePraksa.Application.Modules.User.Commands.EnableUser;
using FluentValidation;

namespace ePraksa.Application.Modules.Users.Commands.EnableUser;

public sealed class EnableUserCommandValidator : AbstractValidator<EnableUserCommand>
{
    public EnableUserCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("User ID must be greater than 0.");
    }
}
