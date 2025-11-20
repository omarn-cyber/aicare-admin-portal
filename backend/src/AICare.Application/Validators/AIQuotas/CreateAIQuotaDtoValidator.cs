using AICare.Application.DTOs.AIQuotas;
using FluentValidation;

namespace AICare.Application.Validators.AIQuotas;

public class CreateAIQuotaDtoValidator : AbstractValidator<CreateAIQuotaDto>
{
    public CreateAIQuotaDtoValidator()
    {
        RuleFor(x => x.ResetPeriod)
            .NotEmpty().WithMessage("ResetPeriod is required")
            .MaximumLength(200).WithMessage("ResetPeriod must not exceed 200 characters");
    }
}
