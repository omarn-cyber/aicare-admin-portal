using AICare.Application.DTOs.Tools;
using FluentValidation;

namespace AICare.Application.Validators.Tools;

public class UpdateToolDtoValidator : AbstractValidator<UpdateToolDto>
{
    public UpdateToolDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters")
            .When(x => x.Name != null);
        RuleFor(x => x.FunctionSchema)
            .NotEmpty().WithMessage("FunctionSchema is required")
            .MaximumLength(200).WithMessage("FunctionSchema must not exceed 200 characters")
            .When(x => x.FunctionSchema != null);
    }
}
