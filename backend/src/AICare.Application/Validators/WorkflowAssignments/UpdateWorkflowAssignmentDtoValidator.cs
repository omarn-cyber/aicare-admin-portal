using AICare.Application.DTOs.WorkflowAssignments;
using FluentValidation;

namespace AICare.Application.Validators.WorkflowAssignments;

public class UpdateWorkflowAssignmentDtoValidator : AbstractValidator<UpdateWorkflowAssignmentDto>
{
    public UpdateWorkflowAssignmentDtoValidator()
    {
    }
}
