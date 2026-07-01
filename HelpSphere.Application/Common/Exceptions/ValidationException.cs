// HelpSphere.Application/Common/Exceptions/ValidationException.cs
namespace HelpSphere.Application.Common.Exceptions;

public class ValidationException : Exception
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException() : base("One or more validation failures occurred.")
        => Errors = new Dictionary<string, string[]>();

    public ValidationException(IDictionary<string, string[]> errors) : this()
        => Errors = errors;
}