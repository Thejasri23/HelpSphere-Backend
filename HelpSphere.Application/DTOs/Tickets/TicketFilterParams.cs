// HelpSphere.Application/DTOs/Tickets/TicketFilterParams.cs
namespace HelpSphere.Application.DTOs.Tickets;

public class TicketFilterParams
{
    public int? StatusId { get; set; }
    public int? PriorityId { get; set; }
    public int? CategoryId { get; set; }
    public int? AssigneeId { get; set; }
    public int? RaisedByUserId { get; set; }
    public bool? UnassignedOnly { get; set; }
    public bool? OverdueOnly { get; set; }
    public string? Search { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}