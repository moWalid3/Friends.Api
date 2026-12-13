using FluentValidation;
using Friends.Api.DTOs.Admin;

namespace Friends.Api.Validators.Admin;

public class EditRolesDtoValidator : AbstractValidator<EditRolesDto>
{
    public EditRolesDtoValidator()
    {
        RuleFor(dto => dto.Roles)
            .NotNull()
            .NotEmpty()
            .WithMessage("At least one role must be selected.");

        RuleForEach(dto => dto.Roles)
            .NotEmpty()
            .WithMessage("Role names must not be empty.");

        RuleFor(dto => dto.Roles)
            .Must(roles => roles is not null &&
                roles.Distinct(StringComparer.OrdinalIgnoreCase).Count() == roles.Count)
            .WithMessage("A role must not be selected more than once.");
    }
}
