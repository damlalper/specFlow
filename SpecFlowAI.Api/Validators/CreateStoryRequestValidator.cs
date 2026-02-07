using FluentValidation;
using SpecFlowAI.Application.DTOs;

namespace SpecFlowAI.Api.Validators;

public class CreateStoryRequestValidator : AbstractValidator<CreateStoryRequest>
{
    public CreateStoryRequestValidator()
    {
        RuleFor(s => s.EpicId)
            .NotEmpty();

        RuleFor(s => s.Title)
            .NotEmpty()
            .MaximumLength(300);
    }
}
