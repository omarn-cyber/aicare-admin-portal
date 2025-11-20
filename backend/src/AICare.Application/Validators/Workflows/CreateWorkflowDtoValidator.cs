using AICare.Application.DTOs.Workflows;
using FluentValidation;

namespace AICare.Application.Validators.Workflows;

public class CreateWorkflowDtoValidator : AbstractValidator<CreateWorkflowDto>
{
    public CreateWorkflowDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");
        RuleFor(x => x.Steps)
            .NotEmpty().WithMessage("Steps is required")
            .MaximumLength(200).WithMessage("Steps must not exceed 200 characters");
    }
}
