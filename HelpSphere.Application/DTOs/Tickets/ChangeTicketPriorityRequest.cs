// HelpSphere.Application/DTOs/Tickets/ChangeTicketPriorityRequest.cs
namespace HelpSphere.Application.DTOs.Tickets;

public record ChangeTicketPriorityRequest(int TicketId, int NewPriorityId);