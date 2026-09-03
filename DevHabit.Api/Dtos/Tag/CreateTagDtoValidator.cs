using FluentValidation;

namespace DevHabit.Api.Dtos.Tag;

public sealed class CreateTagDtoValidator : AbstractValidator<CreateTagDto>
{
    public CreateTagDtoValidator()
    {
        RuleFor(tag => tag.Name)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("Tag name is required.")
            .MinimumLength(2)
            .WithMessage("Tag name must be at least 2 characters.")
            .MaximumLength(50)
            .WithMessage("Tag name cannot exceed 50 characters.");

        RuleFor(tag => tag.Description)
            .MaximumLength(500)
            .WithMessage("Tag description cannot exceed 500 characters.")
            .When(tag => !string.IsNullOrWhiteSpace(tag.Description));
    }
}
