using FluentValidation;

namespace ePraksa.Application.Modules.CompanyProfiles.Commands.Delete;

public sealed class DeleteCompanyProfileCommandValidator
    : AbstractValidator<DeleteCompanyProfileCommand>
{
    public DeleteCompanyProfileCommandValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0)
            .WithMessage("Id must be greater than 0.");
    }
}
