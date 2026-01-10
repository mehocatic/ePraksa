using FluentValidation;

namespace ePraksa.Application.Modules.FavoriteInternships.Commands.Delete
{
    public class DeleteFavoriteInternshipCommandValidator : AbstractValidator<DeleteFavoriteInternshipCommand>
    {
        public DeleteFavoriteInternshipCommandValidator()
        {
            RuleFor(v => v.InternshipId)
                .GreaterThan(0).WithMessage("Internship ID is required.");
        }
    }
}
