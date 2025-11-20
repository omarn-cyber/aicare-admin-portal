using AICare.Application.DTOs.ApiDefinitions;
using FluentValidation;

namespace AICare.Application.Validators.ApiDefinitions;

public class CreateApiDefinitionDtoValidator : AbstractValidator<CreateApiDefinitionDto>
{
    public CreateApiDefinitionDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters");
        RuleFor(x => x.BaseUrl)
            .NotEmpty().WithMessage("BaseUrl is required")
            .MaximumLength(200).WithMessage("BaseUrl must not exceed 200 characters");
        RuleFor(x => x.PathTemplate)
            .NotEmpty().WithMessage("PathTemplate is required")
            .MaximumLength(200).WithMessage("PathTemplate must not exceed 200 characters");
    }
}
