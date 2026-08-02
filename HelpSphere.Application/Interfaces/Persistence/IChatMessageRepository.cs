using HelpSphere.Domain.Entities;

namespace HelpSphere.Application.Interfaces.Persistence;

public interface IChatMessageRepository
{
    Task<ChatMessage?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<List<ChatMessage>> GetConversationAsync(int userAId, int userBId, CancellationToken ct = default);
    Task<List<ChatMessage>> GetByTicketAsync(int ticketId, CancellationToken ct = default);
    Task<List<ChatMessage>> GetLatestPerConversationAsync(int userId, CancellationToken ct = default);
    Task<Dictionary<int, int>> GetUnreadCountsAsync(int userId, CancellationToken ct = default);
    Task AddAsync(ChatMessage message, CancellationToken ct = default);
    void Remove(ChatMessage message);
    Task MarkConversationReadAsync(int userId, int otherUserId, DateTime readAt, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}