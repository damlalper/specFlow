using FluentValidation;
using SpecFlowAI.Application.DTOs;

namespace SpecFlowAI.Api.Validators;

public class CreateEpicRequestValidator : AbstractValidator<CreateEpicRequest>
{
    public CreateEpicRequestValidator()
    {
        RuleFor(e => e.ProjectId)
            .NotEmpty();

        RuleFor(e => e.Title)
            .NotEmpty()
            .MaximumLength(300);
    }
}
