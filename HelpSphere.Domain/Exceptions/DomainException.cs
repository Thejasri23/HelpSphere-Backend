// HelpSphere.Domain/Exceptions/DomainException.cs
namespace HelpSphere.Domain.Exceptions;

public abstract class DomainException(string message) : Exception(message);

public sealed class InvalidTicketStateException(string message) : DomainException(message);

public sealed class UnauthorizedDomainActionException(string message) : DomainException(message);
