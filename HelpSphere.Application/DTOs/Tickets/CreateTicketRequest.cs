// HelpSphere.Application/DTOs/Tickets/CreateTicketRequest.cs
namespace HelpSphere.Application.DTOs.Tickets;

public record CreateTicketRequest(
    string Subject, string Message, int CategoryId, int? PriorityId,
    int RaisedByUserId, Dictionary<int, string>? CustomFieldValues = null);