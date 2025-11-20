using AICare.Application.DTOs.AuditLogs;
using FluentValidation;

namespace AICare.Application.Validators.AuditLogs;

public class UpdateAuditLogDtoValidator : AbstractValidator<UpdateAuditLogDto>
{
    public UpdateAuditLogDtoValidator()
    {
        RuleFor(x => x.EntityType)
            .NotEmpty().WithMessage("EntityType is required")
            .MaximumLength(200).WithMessage("EntityType must not exceed 200 characters")
            .When(x => x.EntityType != null);
    }
}
