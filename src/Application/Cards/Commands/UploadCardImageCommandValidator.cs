using FluentValidation;

namespace Application.Cards.Commands;

public class UploadCardImageCommandValidator : AbstractValidator<UploadCardImageCommand>
{
    public UploadCardImageCommandValidator()
    {
        RuleFor(x => x.CardId).NotEmpty();
        RuleFor(x => x.FileName)
            .NotEmpty()
            .MaximumLength(255)
            .Must(name => Path.GetFileName(name.Replace('\\', '/')) == name)
            .WithMessage("A valid file name is required.")
            .Must(name => Path.GetExtension(name).Equals(".png", StringComparison.OrdinalIgnoreCase))
            .WithMessage("Only PNG images are supported.");
        RuleFor(x => x.FileSize).InclusiveBetween(1, 5 * 1024 * 1024);
        RuleFor(x => x.FileStream).NotNull();
    }
}
