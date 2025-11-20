using AICare.Application.DTOs.Tools;
using FluentValidation;

namespace AICare.Application.Validators.Tools;

public class CreateToolDtoValidator : AbstractValidator<CreateToolDto>
{
    public CreateToolDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");
        RuleFor(x => x.FunctionSchema)
            .NotEmpty().WithMessage("FunctionSchema is required")
            .MaximumLength(200).WithMessage("FunctionSchema must not exceed 200 characters");
    }
}
