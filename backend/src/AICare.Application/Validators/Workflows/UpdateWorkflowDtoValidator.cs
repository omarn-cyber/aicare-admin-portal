using AICare.Application.DTOs.Workflows;
using FluentValidation;

namespace AICare.Application.Validators.Workflows;

public class UpdateWorkflowDtoValidator : AbstractValidator<UpdateWorkflowDto>
{
    public UpdateWorkflowDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters")
            .When(x => x.Name != null);
        RuleFor(x => x.Steps)
            .NotEmpty().WithMessage("Steps is required")
            .MaximumLength(200).WithMessage("Steps must not exceed 200 characters")
            .When(x => x.Steps != null);
    }
}
