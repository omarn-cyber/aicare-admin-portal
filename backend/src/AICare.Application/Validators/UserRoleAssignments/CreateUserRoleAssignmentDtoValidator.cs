using AICare.Application.DTOs.UserRoleAssignments;
using FluentValidation;

namespace AICare.Application.Validators.UserRoleAssignments;

public class CreateUserRoleAssignmentDtoValidator : AbstractValidator<CreateUserRoleAssignmentDto>
{
    public CreateUserRoleAssignmentDtoValidator()
    {
        RuleFor(x => x.UserId)
            .NotEmpty().WithMessage("UserId is required");
        RuleFor(x => x.RoleId)
            .NotEmpty().WithMessage("RoleId is required");
    }
}
