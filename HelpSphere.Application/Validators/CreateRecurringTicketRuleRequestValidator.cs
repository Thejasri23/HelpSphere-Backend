// HelpSphere.Application/Validators/CreateRecurringTicketRuleRequestValidator.cs
using FluentValidation;
using HelpSphere.Application.DTOs.Rules;

namespace HelpSphere.Application.Validators;

public class CreateRecurringTicketRuleRequestValidator : AbstractValidator<CreateRecurringTicketRuleRequest>
{
    public CreateRecurringTicketRuleRequestValidator()
    {
        RuleFor(x => x.TicketTitle).NotEmpty().MaximumLength(255);
        RuleFor(x => x.CategoryId).GreaterThan(0);
        RuleFor(x => x.PriorityId).GreaterThan(0);
        RuleFor(x => x.NextRunAt).GreaterThan(DateTime.UtcNow);
    }
}