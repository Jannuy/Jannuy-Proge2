using FluentValidation;
using KooliProjekt.Application.Data;

namespace KooliProjekt.Application.Features.MeasurmentTypes
{

    public class SaveMeasurmentTypesCommandValidator : AbstractValidator<SaveMeasurmentTypesCommand>
    {
        public SaveMeasurmentTypesCommandValidator(ApplicationDbContext context)
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(50).WithMessage("Title cannot exceed 50 characters")
                .Custom((s, context) =>
                {
                    var command = context.InstanceToValidate;
                });


        }
    }
}

