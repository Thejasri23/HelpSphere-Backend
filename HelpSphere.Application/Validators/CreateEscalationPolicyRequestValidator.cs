// HelpSphere.Application/Validators/CreateEscalationPolicyRequestValidator.cs
using FluentValidation;
using HelpSphere.Application.DTOs.Rules;

namespace HelpSphere.Application.Validators;

public class CreateEscalationPolicyRequestValidator : AbstractValidator<CreateEscalationPolicyRequest>
{
    public CreateEscalationPolicyRequestValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Levels).NotEmpty().WithMessage("A policy needs at least one escalation level.");

        RuleForEach(x => x.Levels).ChildRules(level =>
        {
            level.RuleFor(l => l.DelayMinutesFromPreviousLevel).GreaterThan(0);
            level.RuleFor(l => l.RecipientValue).NotEmpty();
        });

        RuleFor(x => x.RepeatCount).GreaterThanOrEqualTo(0);
        RuleFor(x => x.RepeatWaitMinutes).GreaterThanOrEqualTo(0).When(x => x.RepeatEnabled);
    }
}