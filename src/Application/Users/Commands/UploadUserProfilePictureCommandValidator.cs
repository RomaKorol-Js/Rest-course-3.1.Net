using FluentValidation;

namespace Application.Users.Commands;

public class UplodaUserProfilePictureValidator : AbstractValidator<UploadUserProfilePictureCommand>
{
    public UplodaUserProfilePictureValidator()
    {
        RuleFor(x => x.UserId).NotEmpty();
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255).Must(name => Path.GetFileName(name.Replace('\\', '/')) == name).WithMessage("Valid file name is requirment").Must(name => Path.GetExtension(name).Equals(".png", StringComparison.OrdinalIgnoreCase)).WithMessage("Only png format is supported");
        RuleFor(x => x.FileSize).InclusiveBetween(1, 5 * 1024 * 1024);
        RuleFor(x => x.FileStream).NotNull();
    }
}