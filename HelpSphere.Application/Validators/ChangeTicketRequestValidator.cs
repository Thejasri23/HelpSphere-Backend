// HelpSphere.Application/Validators/CreateTicketRequestValidator.cs
using FluentValidation;
using HelpSphere.Application.DTOs.Tickets;

namespace HelpSphere.Application.Validators;

public class CreateTicketRequestValidator : AbstractValidator<CreateTicketRequest>
{
    public CreateTicketRequestValidator()
    {
        RuleFor(x => x.Subject).NotEmpty().MaximumLength(255);
        RuleFor(x => x.Message).NotEmpty();
        RuleFor(x => x.CategoryId).GreaterThan(0);
        RuleFor(x => x.RaisedByUserId).GreaterThan(0);
    }
}