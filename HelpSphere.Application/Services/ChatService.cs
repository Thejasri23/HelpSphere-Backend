using HelpSphere.Application.Common.Exceptions;
using HelpSphere.Application.DTOs.Chat;
using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Application.Interfaces.Services;
using HelpSphere.Domain.Entities;
using HelpSphere.Domain.Enums;

namespace HelpSphere.Application.Services;

public class ChatService(
    IChatMessageRepository chatMessageRepository,
    IUserRepository userRepository,
    ITicketRepository ticketRepository,
    IDateTimeProvider dateTimeProvider,
    INotificationService notificationService)
{
    public async Task<ChatMessageDto> SendMessageAsync(int senderId, SendMessageRequest request, CancellationToken ct = default)
    {
        var sender = await userRepository.GetByIdAsync(senderId, ct)
            ?? throw new NotFoundException(nameof(User), senderId);

        var recipient = await userRepository.GetByIdAsync(request.RecipientId, ct)
            ?? throw new NotFoundException(nameof(User), request.RecipientId);

        if (sender.Role == UserRole.Customer && recipient.Role != UserRole.Administrator)
            throw new ForbiddenException("Customers can only message an Administrator.");

        var message = new ChatMessage(senderId, request.RecipientId, request.Body, dateTimeProvider.UtcNow);
        if (!string.IsNullOrWhiteSpace(request.AttachmentUrl))
            message.SetAttachment(request.AttachmentUrl, request.AttachmentFileName ?? "attachment",
                request.AttachmentSizeInBytes ?? 0, request.AttachmentContentType ?? "application/octet-stream");

        await chatMessageRepository.AddAsync(message, ct);
        await chatMessageRepository.SaveChangesAsync(ct);

        var dto = new ChatMessageDto(message.Id, senderId, sender.FullName, request.RecipientId, message.Body,
            message.CreatedAt, false, null, message.AttachmentUrl, message.AttachmentFileName, message.AttachmentSizeInBytes);

        await notificationService.NotifyUserAsync(request.RecipientId, "ChatMessageReceived", dto, ct);

        return dto;
    }

    public async Task<List<ChatMessageDto>> GetConversationAsync(int currentUserId, int otherUserId, CancellationToken ct = default)
    {
        var messages = await chatMessageRepository.GetConversationAsync(currentUserId, otherUserId, ct);
        var currentUser = await userRepository.GetByIdAsync(currentUserId, ct);
        var otherUser = await userRepository.GetByIdAsync(otherUserId, ct);

        return messages.Select(m => new ChatMessageDto(
            m.Id, m.SenderId,
            m.SenderId == currentUserId ? currentUser?.FullName ?? "" : otherUser?.FullName ?? "",
            m.RecipientId, m.Body, m.CreatedAt, m.IsRead, m.TicketId,
            m.AttachmentUrl, m.AttachmentFileName, m.AttachmentSizeInBytes)).ToList();
    }

    public async Task<List<ConversationSummaryDto>> GetConversationsAsync(int currentUserId, CancellationToken ct = default)
    {
        var latest = await chatMessageRepository.GetLatestPerConversationAsync(currentUserId, ct);
        var unreadCounts = await chatMessageRepository.GetUnreadCountsAsync(currentUserId, ct);

        var grouped = latest
            .GroupBy(m => m.SenderId == currentUserId ? m.RecipientId : m.SenderId)
            .Select(g => g.OrderByDescending(m => m.CreatedAt).First());

        var result = new List<ConversationSummaryDto>();
        foreach (var message in grouped)
        {
            var otherUserId = message.SenderId == currentUserId ? message.RecipientId : message.SenderId;
            var otherUser = await userRepository.GetByIdAsync(otherUserId, ct);
            if (otherUser is null) continue;

            result.Add(new ConversationSummaryDto(
                otherUserId, otherUser.FullName, otherUser.Role.ToString(),
                message.Body, message.CreatedAt,
                unreadCounts.GetValueOrDefault(otherUserId)));
        }

        return result.OrderByDescending(c => c.LastMessageAt).ToList();
    }

    public async Task MarkConversationReadAsync(int currentUserId, int otherUserId, CancellationToken ct = default)
    {
        await chatMessageRepository.MarkConversationReadAsync(currentUserId, otherUserId, dateTimeProvider.UtcNow, ct);
        await chatMessageRepository.SaveChangesAsync(ct);
    }

    public async Task DeleteMessageAsync(int currentUserId, int messageId, CancellationToken ct = default)
    {
        var message = await chatMessageRepository.GetByIdAsync(messageId, ct)
            ?? throw new NotFoundException(nameof(ChatMessage), messageId);

        if (message.SenderId != currentUserId)
            throw new ForbiddenException("You can only delete your own messages.");

        chatMessageRepository.Remove(message);
        await chatMessageRepository.SaveChangesAsync(ct);
    }

    public async Task DeleteConversationAsync(int currentUserId, int otherUserId, CancellationToken ct = default)
    {
        var messages = await chatMessageRepository.GetConversationAsync(currentUserId, otherUserId, ct);
        foreach (var message in messages)
            chatMessageRepository.Remove(message);

        await chatMessageRepository.SaveChangesAsync(ct);
    }

    public async Task<List<ChatMessageDto>> GetTicketConversationAsync(int currentUserId, int ticketId, CancellationToken ct = default)
    {
        var messages = await chatMessageRepository.GetByTicketAsync(ticketId, ct);

        var participantIds = messages.Select(m => m.SenderId).Concat(messages.Select(m => m.RecipientId)).Distinct();
        var names = new Dictionary<int, string>();
        foreach (var id in participantIds)
        {
            var user = await userRepository.GetByIdAsync(id, ct);
            if (user is not null) names[id] = user.FullName;
        }

        return messages.Select(m => new ChatMessageDto(
            m.Id, m.SenderId, names.GetValueOrDefault(m.SenderId, ""),
            m.RecipientId, m.Body, m.CreatedAt, m.IsRead, m.TicketId,
            m.AttachmentUrl, m.AttachmentFileName, m.AttachmentSizeInBytes)).ToList();
    }

    public async Task<ChatMessageDto> SendTicketMessageAsync(int senderId, int ticketId, SendTicketMessageRequest request, CancellationToken ct = default)
    {
        var ticket = await ticketRepository.GetByIdAsync(ticketId, ct)
            ?? throw new NotFoundException(nameof(Ticket), ticketId);

        if (ticket.AssigneeId is null)
            throw new ValidationException(new Dictionary<string, string[]>
            {
                ["ticket"] = ["This ticket has no assigned agent yet — chat isn't available until it's assigned."]
            });

        var recipientId = senderId == ticket.RaisedByUserId ? ticket.AssigneeId.Value : ticket.RaisedByUserId;

        var sender = await userRepository.GetByIdAsync(senderId, ct)
            ?? throw new NotFoundException(nameof(User), senderId);

        var message = new ChatMessage(senderId, recipientId, request.Body, dateTimeProvider.UtcNow, ticketId);
        if (!string.IsNullOrWhiteSpace(request.AttachmentUrl))
            message.SetAttachment(request.AttachmentUrl, request.AttachmentFileName ?? "attachment",
                request.AttachmentSizeInBytes ?? 0, request.AttachmentContentType ?? "application/octet-stream");

        await chatMessageRepository.AddAsync(message, ct);
        await chatMessageRepository.SaveChangesAsync(ct);

        var dto = new ChatMessageDto(message.Id, senderId, sender.FullName, recipientId, request.Body,
            message.CreatedAt, false, ticketId, message.AttachmentUrl, message.AttachmentFileName, message.AttachmentSizeInBytes);

        await notificationService.NotifyUserAsync(recipientId, "TicketChatMessageReceived", dto, ct);

        return dto;
    }
}