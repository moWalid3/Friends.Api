using FluentValidation;
using Friends.Api.DTOs.Auth;

namespace Friends.Api.Validators.Auth;

public class RegisterMemberUserDtoValidator : AbstractValidator<RegisterMemberUserDto>
{
    public RegisterMemberUserDtoValidator()
    {
        RuleFor(dto => dto.Name)
            .NotEmpty()
            .WithMessage("Name must not be empty")
            .MaximumLength(50)
            .WithMessage("Name can not exceed 50 characters");

        RuleFor(dto => dto.Email)
            .NotEmpty()
            .WithMessage("Email must not be empty")
            .MaximumLength(300)
            .WithMessage("Email can not exceed 300 characters")
            .EmailAddress()
            .WithMessage("Must be a valid email address");

        RuleFor(dto => dto.Password)
            .NotEmpty()
            .WithMessage("Password must not be empty")
            .MinimumLength(8)
            .WithMessage("Password must be at least 8 characters")
            .Matches(@"^(?=.*[A-Z])(?=.*[a-z])(?=.*\d)(?=.*[^A-Za-z0-9]).+$")
            .WithMessage("Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character.");

        RuleFor(dto => dto.Description)
            .MaximumLength(500)
            .WithMessage("Description can not exceed 500 characters");

        RuleFor(dto => dto.City)
            .NotEmpty()
            .WithMessage("City must not be empty")
            .MaximumLength(100)
            .WithMessage("City can not exceed 100 characters");

        RuleFor(dto => dto.Country)
            .NotEmpty()
            .WithMessage("Country must not be empty")
            .MaximumLength(100)
            .WithMessage("Country can not exceed 100 characters");

        RuleFor(dto => dto.Gender)
            .IsInEnum()
            .WithMessage("Gender must be a valid gender");

        RuleFor(dto => dto.DateOfBirth)
            .NotEmpty()
            .WithMessage("Date of birth must not be empty")
            .LessThan(DateOnly.FromDateTime(DateTime.UtcNow))
            .WithMessage("Date of birth must be in the past");
    }
}
