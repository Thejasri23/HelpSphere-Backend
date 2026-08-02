// HelpSphere.Application/Validators/CreateAgentRequestValidator.cs
using FluentValidation;
using HelpSphere.Application.DTOs.Auth;

namespace HelpSphere.Application.Validators;

public class CreateAgentRequestValidator : AbstractValidator<CreateAgentRequest>
{
    public CreateAgentRequestValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(150);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Username)
            .NotEmpty()
            .MinimumLength(3)
            .MaximumLength(50);

        RuleFor(x => x.TemporaryPassword)
            .NotEmpty()
            .MinimumLength(8);

        RuleFor(x => x.Department)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.JoinedDate)
            .NotEmpty()
            .LessThanOrEqualTo(DateTime.Today)
            .WithMessage("Joined date cannot be in the future.");
    }
}