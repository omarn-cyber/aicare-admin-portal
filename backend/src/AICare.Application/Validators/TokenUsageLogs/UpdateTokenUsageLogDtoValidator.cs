using AICare.Application.DTOs.TokenUsageLogs;
using FluentValidation;

namespace AICare.Application.Validators.TokenUsageLogs;

public class UpdateTokenUsageLogDtoValidator : AbstractValidator<UpdateTokenUsageLogDto>
{
    public UpdateTokenUsageLogDtoValidator()
    {
    }
}
