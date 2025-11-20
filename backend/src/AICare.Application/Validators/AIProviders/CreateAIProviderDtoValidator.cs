using AICare.Application.DTOs.AIProviders;
using FluentValidation;

namespace AICare.Application.Validators.AIProviders;

public class CreateAIProviderDtoValidator : AbstractValidator<CreateAIProviderDto>
{
    public CreateAIProviderDtoValidator()
    {
        RuleFor(x => x.ProviderName)
            .NotEmpty().WithMessage("ProviderName is required")
            .MaximumLength(200).WithMessage("ProviderName must not exceed 200 characters");
        RuleFor(x => x.ApiKey)
            .NotEmpty().WithMessage("ApiKey is required")
            .MaximumLength(200).WithMessage("ApiKey must not exceed 200 characters");
        RuleFor(x => x.Model)
            .NotEmpty().WithMessage("Model is required")
            .MaximumLength(200).WithMessage("Model must not exceed 200 characters");
    }
}
