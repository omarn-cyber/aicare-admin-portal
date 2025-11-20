using AICare.Application.DTOs.IntegrationProfiles;
using FluentValidation;

namespace AICare.Application.Validators.IntegrationProfiles;

public class UpdateIntegrationProfileDtoValidator : AbstractValidator<UpdateIntegrationProfileDto>
{
    public UpdateIntegrationProfileDtoValidator()
    {
        RuleFor(x => x.ActionType)
            .NotEmpty().WithMessage("ActionType is required")
            .MaximumLength(200).WithMessage("ActionType must not exceed 200 characters")
            .When(x => x.ActionType != null);
        RuleFor(x => x.DataType)
            .NotEmpty().WithMessage("DataType is required")
            .MaximumLength(200).WithMessage("DataType must not exceed 200 characters")
            .When(x => x.DataType != null);
    }
}
