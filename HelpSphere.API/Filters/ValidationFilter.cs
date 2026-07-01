// HelpSphere.Api/Filters/ValidationFilter.cs
using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;

namespace HelpSphere.Api.Filters;

// Runs FluentValidation validators registered in DI against action arguments automatically.
public class ValidationFilter(IServiceProvider serviceProvider) : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        foreach (var argument in context.ActionArguments.Values)
        {
            if (argument is null) continue;

            var validatorType = typeof(IValidator<>).MakeGenericType(argument.GetType());
            var validator = serviceProvider.GetService(validatorType) as IValidator;
            if (validator is null) continue;

            var validationContext = new ValidationContext<object>(argument);
            var result = await validator.ValidateAsync(validationContext);

            if (!result.IsValid)
                throw new ValidationException(result.Errors);
        }

        await next();
    }
}