using AICare.Application.DTOs.IntegrationLogs;
using FluentValidation;

namespace AICare.Application.Validators.IntegrationLogs;

public class CreateIntegrationLogDtoValidator : AbstractValidator<CreateIntegrationLogDto>
{
    public CreateIntegrationLogDtoValidator()
    {
        RuleFor(x => x.ProfileId)
            .NotEmpty().WithMessage("ProfileId is required");
        RuleFor(x => x.ApiDefinitionId)
            .NotEmpty().WithMessage("ApiDefinitionId is required");
    }
}
