// HelpSphere.Application/DTOs/Tickets/ChangeTicketStatusRequest.cs
namespace HelpSphere.Application.DTOs.Tickets;

public record ChangeTicketStatusRequest(int TicketId, int NewStatusId);