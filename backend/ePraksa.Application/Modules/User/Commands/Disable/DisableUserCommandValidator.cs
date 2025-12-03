using ePraksa.Application.Modules.User.Commands.DisableUser;
using FluentValidation;

namespace ePraksa.Application.Modules.Users.Commands.Disable;

public sealed class DisableUserCommandValidator : AbstractValidator<DisableUserCommand>
{
    public DisableUserCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0).WithMessage("User ID must be greater than 0.");
    }
}
