// HelpSphere.Application/Common/Mapping/MappingExtensions.cs
using HelpSphere.Application.DTOs.Lookups;
using HelpSphere.Application.DTOs.Tickets;
using HelpSphere.Application.DTOs.Users;
using HelpSphere.Domain.Entities;

namespace HelpSphere.Application.Common.Mapping;

public static class MappingExtensions
{
    public static UserDto ToDto(this User user) =>
        new(user.Id, user.FullName, user.Email, user.Username, user.Role.ToString(), user.IsActive);

    public static UserSummaryDto ToSummaryDto(this User user) =>
        new(user.Id, user.FullName, user.Email);

    public static TicketStatusDto ToDto(this TicketStatus status, int ticketCount) =>
        new(status.Id, status.Name, status.CssClassOrColor, status.IsBuiltIn,
            status.IsChangeableByCustomer, status.IsResolvedState, status.DisplayOrder, ticketCount);

    public static TicketPriorityDto ToDto(this TicketPriority priority, int ticketCount) =>
        new(priority.Id, priority.Name, priority.CssClassOrColor, priority.Weight,
            priority.IsSelectableByCustomer, ticketCount);

    public static CustomFieldDto ToDto(this CustomField field) =>
        new(field.Id, field.CategoryId, field.FieldName, field.Type, field.IsStaffOnly, field.IsRequired, field.OptionsCsv);

    public static TicketCategoryDto ToDto(this TicketCategory category, int ticketCount) =>
        new(category.Id, category.Name, category.IsPublic, category.DefaultPriorityId,
            category.AutoAssign, category.DefaultDueDateDays, ticketCount,
            category.CustomFields.Select(f => f.ToDto()).ToList());

    public static TicketReplyDto ToDto(this TicketReply reply, TicketAttachment? attachment = null) => new(
    reply.Id, reply.Author?.FullName ?? "Unknown", reply.IsStaffReply, reply.Message,
    reply.CreatedAt, reply.RatedHelpfulValue,
    attachment?.StoragePath, attachment?.FileName, attachment?.SizeInBytes);
    public static TicketSummaryDto ToSummaryDto(this Ticket ticket)
    {
        var lastReply = ticket.Replies.OrderByDescending(r => r.CreatedAt).FirstOrDefault();
        var isOverdue = ticket.DueDate.HasValue
            && ticket.ResolvedAt is null
            && ticket.DueDate.Value < DateTime.UtcNow;

        return new TicketSummaryDto(
    ticket.Id, ticket.TrackingId, ticket.Subject,
    ticket.RaisedBy?.FullName ?? "Unknown",
    ticket.Status?.Name ?? string.Empty, ticket.Status?.CssClassOrColor ?? string.Empty,
    ticket.Priority?.Name ?? string.Empty, ticket.Priority?.CssClassOrColor ?? string.Empty,
    ticket.Assignee?.FullName, ticket.AssigneeId, ticket.Assignee?.AvatarUrl,
    ticket.CreatedAt, ticket.UpdatedAt ?? ticket.CreatedAt, ticket.ResolvedAt,
    lastReply?.Author?.FullName, isOverdue);
    }

    public static TicketDetailDto ToDetailDto(this Ticket ticket) => new(
     ticket.Id, ticket.TrackingId, ticket.Subject,
     ticket.RaisedBy?.FullName ?? "Unknown", ticket.RaisedBy?.Email ?? string.Empty,
     ticket.StatusId, ticket.Status?.Name ?? string.Empty,
     ticket.PriorityId, ticket.Priority?.Name ?? string.Empty,
     ticket.CategoryId, ticket.Category?.Name ?? string.Empty,
     ticket.Assignee?.FullName, ticket.AssigneeId, ticket.Assignee?.AvatarUrl, ticket.AssignedBy?.FullName,
     ticket.CreatedAt, ticket.UpdatedAt, ticket.DueDate, ticket.ResolvedAt, ticket.ClosedAt, ticket.TimeWorked,
     ticket.Replies.OrderBy(r => r.CreatedAt).Select(r => r.ToDto()).ToList(),
     ticket.Collaborators.Select(c => c.User?.FullName ?? "Unknown").ToList());
}