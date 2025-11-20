using AICare.Application.DTOs.ApiDefinitions;
using FluentValidation;

namespace AICare.Application.Validators.ApiDefinitions;

public class UpdateApiDefinitionDtoValidator : AbstractValidator<UpdateApiDefinitionDto>
{
    public UpdateApiDefinitionDtoValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required")
            .MaximumLength(200).WithMessage("Name must not exceed 200 characters")
            .When(x => x.Name != null);
        RuleFor(x => x.BaseUrl)
            .NotEmpty().WithMessage("BaseUrl is required")
            .MaximumLength(200).WithMessage("BaseUrl must not exceed 200 characters")
            .When(x => x.BaseUrl != null);
        RuleFor(x => x.PathTemplate)
            .NotEmpty().WithMessage("PathTemplate is required")
            .MaximumLength(200).WithMessage("PathTemplate must not exceed 200 characters")
            .When(x => x.PathTemplate != null);
    }
}
