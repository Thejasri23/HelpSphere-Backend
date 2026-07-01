// HelpSphere.Api/Middleware/ExceptionHandlingMiddleware.cs
using System.Net;
using System.Text.Json;
using HelpSphere.Application.Common.Exceptions;

namespace HelpSphere.Api.Middleware;

public class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title) = exception switch
        {
            NotFoundException => (HttpStatusCode.NotFound, "Resource not found"),
            ForbiddenException => (HttpStatusCode.Forbidden, "Forbidden"),
            ValidationException => (HttpStatusCode.BadRequest, "Validation failed"),
            FluentValidation.ValidationException => (HttpStatusCode.BadRequest, "Validation failed"),
            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred")
        };

        if (statusCode == HttpStatusCode.InternalServerError)
            logger.LogError(exception, "Unhandled exception processing {Method} {Path}",
                context.Request.Method, context.Request.Path);
        else
            logger.LogWarning("{ExceptionType}: {Message}", exception.GetType().Name, exception.Message);

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var problem = new Dictionary<string, object?>
        {
            ["title"] = title,
            ["status"] = (int)statusCode,
            ["detail"] = exception.Message
        };

        if (exception is ValidationException appValidationEx)
            problem["errors"] = appValidationEx.Errors;
        else if (exception is FluentValidation.ValidationException fluentValidationEx)
            problem["errors"] = fluentValidationEx.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

        await context.Response.WriteAsync(JsonSerializer.Serialize(problem));
    }
}