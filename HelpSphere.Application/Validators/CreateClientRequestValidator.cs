// HelpSphere.Application/Validators/CreateClientRequestValidator.cs
using FluentValidation;
using HelpSphere.Application.DTOs.Auth;

namespace HelpSphere.Application.Validators;

public class CreateClientRequestValidator : AbstractValidator<CreateClientRequest>
{
    public CreateClientRequestValidator()
    {
        RuleFor(x => x.FullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Username).NotEmpty().MinimumLength(3).MaximumLength(50);
        RuleFor(x => x.TemporaryPassword).NotEmpty().MinimumLength(8);
        RuleFor(x => x.CompanyName).NotEmpty().MaximumLength(150);
    }
}