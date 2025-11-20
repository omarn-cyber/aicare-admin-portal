using AICare.Application.DTOs.TokenUsageLogs;
using FluentValidation;

namespace AICare.Application.Validators.TokenUsageLogs;

public class CreateTokenUsageLogDtoValidator : AbstractValidator<CreateTokenUsageLogDto>
{
    public CreateTokenUsageLogDtoValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required");
        RuleFor(x => x.FacilityId)
            .NotEmpty().WithMessage("FacilityId is required");
        RuleFor(x => x.ProviderId)
            .NotEmpty().WithMessage("ProviderId is required");
    }
}
