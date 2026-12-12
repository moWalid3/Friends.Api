using FluentValidation;
using Friends.Api.DTOs.Messages;

namespace Friends.Api.Validators.Messages;

public class SendMessageDtoValidator : AbstractValidator<SendMessageDto>
{
    public SendMessageDtoValidator()
    {
        RuleFor(message => message.RecipientId)
            .NotEmpty()
            .WithMessage("A recipient is required.");

        RuleFor(message => message.Content)
            .Must(content => !string.IsNullOrWhiteSpace(content) && content.Trim().Length <= 2000)
            .WithMessage("Message content must be between 1 and 2000 characters.");
    }
}
