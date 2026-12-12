using FluentValidation;
using Friends.Api.DTOs.Members;

namespace Friends.Api.Validators.Members;

public class UpdateMemberDtoValidator : AbstractValidator<UpdateMemberDto>
{
    public UpdateMemberDtoValidator()
    {
        RuleFor(dto => dto.Name)
            .NotEmpty()
            .WithMessage("Name must not be empty")
            .MaximumLength(50)
            .WithMessage("Name can not exceed 50 characters");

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
