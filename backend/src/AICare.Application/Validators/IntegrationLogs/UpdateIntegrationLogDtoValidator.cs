using AICare.Application.DTOs.IntegrationLogs;
using FluentValidation;

namespace AICare.Application.Validators.IntegrationLogs;

public class UpdateIntegrationLogDtoValidator : AbstractValidator<UpdateIntegrationLogDto>
{
    public UpdateIntegrationLogDtoValidator()
    {
    }
}
