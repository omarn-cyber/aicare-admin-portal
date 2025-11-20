using AICare.Application.DTOs.AuditLogs;
using FluentValidation;

namespace AICare.Application.Validators.AuditLogs;

public class CreateAuditLogDtoValidator : AbstractValidator<CreateAuditLogDto>
{
    public CreateAuditLogDtoValidator()
    {
        RuleFor(x => x.EntityType)
            .NotEmpty().WithMessage("EntityType is required")
            .MaximumLength(200).WithMessage("EntityType must not exceed 200 characters");
        RuleFor(x => x.EntityId)
            .NotEmpty().WithMessage("EntityId is required");
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required");
        RuleFor(x => x.FacilityId)
            .NotEmpty().WithMessage("FacilityId is required");
    }
}
