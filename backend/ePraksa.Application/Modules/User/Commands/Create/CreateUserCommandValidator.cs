using ePraksa.Application.Modules.Users.Commands.CreateUser;
using FluentValidation;

namespace ePraksa.Application.Modules.User.Commands.CreateUser;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email format is invalid.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(6).WithMessage("Password must be at least 6 characters long.");

        RuleFor(x => x.UserType)
            .NotEmpty().WithMessage("UserType is required.")
            .Must(x => x == "student" || x == "company" || x == "admin")
            .WithMessage("UserType must be 'student', 'company', or 'admin'.");
    }
}
