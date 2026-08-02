namespace HelpSphere.Application.DTOs.Chat;

public record ConversationSummaryDto(int OtherUserId, string OtherUserName, string OtherUserRole, string? LastMessage, DateTime? LastMessageAt, int UnreadCount);