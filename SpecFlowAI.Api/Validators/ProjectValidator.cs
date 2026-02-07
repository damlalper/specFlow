using FluentValidation;
using SpecFlowAI.Domain.Entities;
using SpecFlowAI.Domain.Enums;

namespace SpecFlowAI.Api.Validators;

public class ProjectValidator : AbstractValidator<Project>
{
    public ProjectValidator()
    {
        RuleFor(p => p.Name)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(p => p.Description)
            .MaximumLength(2000);

        RuleFor(p => p.Status)
            .IsInEnum();
    }
}

