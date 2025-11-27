using FluentValidation;

namespace ePraksa.Application.Modules.CompanyProfiles.Commands.Create;

public sealed class CreateCompanyProfileCommandValidator
    : AbstractValidator<CreateCompanyProfileCommand>
{
    public CreateCompanyProfileCommandValidator()
    {
        RuleFor(x => x.UserId).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
        RuleFor(x => x.Website).MaximumLength(200).When(x => !string.IsNullOrEmpty(x.Website));
    }
}
