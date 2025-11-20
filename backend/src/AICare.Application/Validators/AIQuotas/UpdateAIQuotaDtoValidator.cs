using AICare.Application.DTOs.AIQuotas;
using FluentValidation;

namespace AICare.Application.Validators.AIQuotas;

public class UpdateAIQuotaDtoValidator : AbstractValidator<UpdateAIQuotaDto>
{
    public UpdateAIQuotaDtoValidator()
    {
        RuleFor(x => x.ResetPeriod)
            .NotEmpty().WithMessage("ResetPeriod is required")
            .MaximumLength(200).WithMessage("ResetPeriod must not exceed 200 characters")
            .When(x => x.ResetPeriod != null);
    }
}
