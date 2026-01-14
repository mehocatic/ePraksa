using FluentValidation;
using Microsoft.AspNetCore.Http;

namespace ePraksa.Application.Modules.Internships.Commands.UpdateInternship
{
    public class UpdateInternshipCommandValidator : AbstractValidator<UpdateInternshipCommand>
    {
        public UpdateInternshipCommandValidator(IHttpContextAccessor http)
        {
            RuleFor(v => v.Id)
                .GreaterThan(0).WithMessage("Invalid Internship ID.");

            RuleFor(v => v.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(200).WithMessage("Name must not exceed 200 characters.");

            // CompanyId is required only for admin.
            When(_ => http.HttpContext?.User?.FindFirst("is_admin")?.Value == "true", () =>
            {
                RuleFor(v => v.CompanyId)
                    .GreaterThan(0).WithMessage("A valid Company ID is required.");
            });

            RuleFor(v => v.DurationMonths)
                .GreaterThan(0).WithMessage("Duration must be at least 1 month.");

            RuleFor(v => v.DateEnd)
                .GreaterThan(DateTime.UtcNow)
                .When(v => v.DateEnd.HasValue)
                .WithMessage("End date must be in the future.");
        }
    }
}
