using FluentValidation;

namespace ePraksa.Application.Modules.CompanyProfiles.Commands.Disable;

public sealed class DisableCompanyProfileCommandValidator
    : AbstractValidator<DisableCompanyProfileCommand>
{
    public DisableCompanyProfileCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
    }
}
