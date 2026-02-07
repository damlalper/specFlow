using FluentValidation;
using SpecFlowAI.Application.DTOs;

namespace SpecFlowAI.Api.Validators;

public class CreateProjectRequestValidator : AbstractValidator<CreateProjectRequest>
{
    public CreateProjectRequestValidator()
    {
        RuleFor(p => p.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(p => p.Description)
            .MaximumLength(2000);
    }
}
