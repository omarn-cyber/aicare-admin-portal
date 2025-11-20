using AICare.Application.DTOs.AIProviders;
using FluentValidation;

namespace AICare.Application.Validators.AIProviders;

public class UpdateAIProviderDtoValidator : AbstractValidator<UpdateAIProviderDto>
{
    public UpdateAIProviderDtoValidator()
    {
        RuleFor(x => x.ProviderName)
            .NotEmpty().WithMessage("ProviderName is required")
            .MaximumLength(200).WithMessage("ProviderName must not exceed 200 characters")
            .When(x => x.ProviderName != null);
        RuleFor(x => x.ApiKey)
            .NotEmpty().WithMessage("ApiKey is required")
            .MaximumLength(200).WithMessage("ApiKey must not exceed 200 characters")
            .When(x => x.ApiKey != null);
        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("Model is required")
            .MaximumLength(200).WithMessage("Model must not exceed 200 characters")
            .When(x => x.Model != null);
    }
}
