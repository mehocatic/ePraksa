using FluentValidation;

namespace ePraksa.Application.Modules.FavoriteInternships.Commands.Create
{
    public class CreateFavoriteInternshipCommandValidator : AbstractValidator<CreateFavoriteInternshipCommand>
    {
        public CreateFavoriteInternshipCommandValidator()
        {
            RuleFor(v => v.InternshipId)
                .GreaterThan(0).WithMessage("Internship ID is required.");
        }
    }
}
