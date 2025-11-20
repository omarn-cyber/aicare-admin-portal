using AICare.Application.DTOs.FieldMappings;
using FluentValidation;

namespace AICare.Application.Validators.FieldMappings;

public class UpdateFieldMappingDtoValidator : AbstractValidator<UpdateFieldMappingDto>
{
    public UpdateFieldMappingDtoValidator()
    {
        RuleFor(x => x.SourceField)
            .NotEmpty().WithMessage("SourceField is required")
            .MaximumLength(200).WithMessage("SourceField must not exceed 200 characters")
            .When(x => x.SourceField != null);
        RuleFor(x => x.TargetField)
            .NotEmpty().WithMessage("TargetField is required")
            .MaximumLength(200).WithMessage("TargetField must not exceed 200 characters")
            .When(x => x.TargetField != null);
    }
}
