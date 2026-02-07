using FluentValidation;
using SpecFlowAI.Application.DTOs;

namespace SpecFlowAI.Api.Validators;

public class SpecGenerationRequestValidator : AbstractValidator<SpecGenerationRequestDto>
{
    public SpecGenerationRequestValidator()
    {
        RuleFor(r => r.ProjectId)
            .NotEmpty();

        RuleFor(r => r.Idea)
            .NotEmpty()
            .MaximumLength(5000);
    }
}
