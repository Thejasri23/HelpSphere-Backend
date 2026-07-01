// HelpSphere.Application/Common/Exceptions/ForbiddenException.cs
namespace HelpSphere.Application.Common.Exceptions;

public class ForbiddenException(string message = "You are not allowed to perform this action.")
    : Exception(message);