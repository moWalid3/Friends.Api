using FluentValidation;
using Friends.Api.DTOs.Photos;

namespace Friends.Api.Validators.Photos;

public class CreatePhotoDtoValidator : AbstractValidator<CreatePhotoDto>
{
    private const long MaxFileSize = 5 * 1024 * 1024;

    private static readonly string[] AllowedExtensions =
    [
        ".jpg",
        ".jpeg",
        ".png",
        ".webp"
    ];

    public CreatePhotoDtoValidator()
    {
        RuleFor(x => x.File)
            .NotNull()
            .WithMessage("Please select a photo.");

        RuleFor(x => x.File!)
            .Must(file => file.Length > 0)
            .WithMessage("The file cannot be empty.")
            .Must(file => file.Length <= MaxFileSize)
            .WithMessage("The maximum file size is 5 MB.")
            .Must(file =>
                AllowedExtensions.Contains(
                    Path.GetExtension(file.FileName),
                    StringComparer.OrdinalIgnoreCase))
            .WithMessage("Only JPG, JPEG, PNG and WEBP files are allowed.")
            .When(x => x.File is not null);
    }
}
