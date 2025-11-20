using AICare.Application.DTOs.IntegrationProfiles;
using FluentValidation;

namespace AICare.Application.Validators.IntegrationProfiles;

public class CreateIntegrationProfileDtoValidator : AbstractValidator<CreateIntegrationProfileDto>
{
    public CreateIntegrationProfileDtoValidator()
    {
        RuleFor(x => x.ActionType)
            .NotEmpty().WithMessage("ActionType is required")
            .MaximumLength(200).WithMessage("ActionType must not exceed 200 characters");
        RuleFor(x => x.DataType)
            .NotEmpty().WithMessage("DataType is required")
            .MaximumLength(200).WithMessage("DataType must not exceed 200 characters");
        RuleFor(x => x.ApiDefinitionId)
            .NotEmpty().WithMessage("ApiDefinitionId is required");
    }
}
