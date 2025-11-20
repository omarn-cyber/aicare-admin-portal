using AICare.Application.DTOs.Prompts;
using FluentValidation;

namespace AICare.Application.Validators.Prompts;

public class CreatePromptDtoValidator : AbstractValidator<CreatePromptDto>
{
    public CreatePromptDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");
        RuleFor(x => x.PromptText)
            .NotEmpty().WithMessage("PromptText is required")
            .MaximumLength(200).WithMessage("PromptText must not exceed 200 characters");
        RuleFor(x => x.Language)
            .NotEmpty().WithMessage("Language is required")
            .MaximumLength(200).WithMessage("Language must not exceed 200 characters");
    }
}
