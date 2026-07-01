// HelpSphere.Application/DTOs/Tickets/AssignTicketRequest.cs
namespace HelpSphere.Application.DTOs.Tickets;

public record AssignTicketRequest(int TicketId, int AssigneeUserId, int AssignedByUserId);