using AICare.Application.DTOs.WorkflowAssignments;
using FluentValidation;

namespace AICare.Application.Validators.WorkflowAssignments;

public class CreateWorkflowAssignmentDtoValidator : AbstractValidator<CreateWorkflowAssignmentDto>
{
    public CreateWorkflowAssignmentDtoValidator()
    {
        RuleFor(x => x.WorkflowId)
            .NotEmpty().WithMessage("WorkflowId is required");
    }
}
