using FluentValidation;

namespace ePraksa.Application.Modules.CompanyProfiles.Commands.Update;

public sealed class UpdateCompanyProfileCommandValidator
    : AbstractValidator<UpdateCompanyProfileCommand>
{
    public UpdateCompanyProfileCommandValidator()
    {
        RuleFor(x => x.Id).GreaterThan(0);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(200);
    }
}
