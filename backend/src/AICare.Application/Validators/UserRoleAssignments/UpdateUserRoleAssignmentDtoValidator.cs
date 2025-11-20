using AICare.Application.DTOs.UserRoleAssignments;
using FluentValidation;

namespace AICare.Application.Validators.UserRoleAssignments;

public class UpdateUserRoleAssignmentDtoValidator : AbstractValidator<UpdateUserRoleAssignmentDto>
{
    public UpdateUserRoleAssignmentDtoValidator()
    {
    }
}
