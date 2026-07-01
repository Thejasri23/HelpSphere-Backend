// HelpSphere.Domain/Common/Guard.cs
namespace HelpSphere.Domain.Common;

internal static class Guard
{
    public static string NotEmpty(string value, string paramName) =>
        string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException($"{paramName} cannot be empty.", paramName)
            : value;

    public static T NotNull<T>(T? value, string paramName) where T : class =>
        value ?? throw new ArgumentNullException(paramName);
}