// HelpSphere.Application/Validators/AddTicketReplyRequestValidator.cs
using FluentValidation;
using HelpSphere.Application.DTOs.Tickets;

namespace HelpSphere.Application.Validators;

public class AddTicketReplyRequestValidator : AbstractValidator<AddTicketReplyRequest>
{
    public AddTicketReplyRequestValidator()
    {
        RuleFor(x => x.TicketId).GreaterThan(0);
        RuleFor(x => x.AuthorUserId).GreaterThan(0);
        RuleFor(x => x.Message).NotEmpty();
    }
}