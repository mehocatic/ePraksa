using FluentValidation;

namespace ePraksa.Application.Modules.CompanyProfiles.Commands.Enable;

public sealed class EnableCompanyProfileCommandValidator
    : AbstractValidator<EnableCompanyProfileCommand>
{
    public EnableCompanyProfileCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
