using AICare.Application.DTOs.FieldMappings;
using FluentValidation;

namespace AICare.Application.Validators.FieldMappings;

public class CreateFieldMappingDtoValidator : AbstractValidator<CreateFieldMappingDto>
{
    public CreateFieldMappingDtoValidator()
    {
        RuleFor(x => x.ProfileId)
            .NotEmpty().WithMessage("ProfileId is required");
        RuleFor(x => x.SourceField)
            .NotEmpty().WithMessage("SourceField is required")
            .MaximumLength(200).WithMessage("SourceField must not exceed 200 characters");
        RuleFor(x => x.TargetField)
            .NotEmpty().WithMessage("TargetField is required")
            .MaximumLength(200).WithMessage("TargetField must not exceed 200 characters");
    }
}
