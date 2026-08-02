using HelpSphere.Application.Interfaces.Persistence;
using HelpSphere.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpSphere.Infrastructure.Persistence.Repositories;

public class ChatMessageRepository(AppDbContext context) : IChatMessageRepository
{
    public Task<ChatMessage?> GetByIdAsync(int id, CancellationToken ct = default) =>
        context.ChatMessages.FirstOrDefaultAsync(m => m.Id == id, ct);

    public async Task<List<ChatMessage>> GetConversationAsync(int userAId, int userBId, CancellationToken ct = default) =>
        await context.ChatMessages
            .Where(m => (m.SenderId == userAId && m.RecipientId == userBId)
                     || (m.SenderId == userBId && m.RecipientId == userAId))
            .OrderBy(m => m.CreatedAt)
            .ToListAsync(ct);

    public async Task<List<ChatMessage>> GetByTicketAsync(int ticketId, CancellationToken ct = default) =>
        await context.ChatMessages
            .Where(m => m.TicketId == ticketId)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync(ct);

    public async Task<List<ChatMessage>> GetLatestPerConversationAsync(int userId, CancellationToken ct = default) =>
        await context.ChatMessages
            .Where(m => m.SenderId == userId || m.RecipientId == userId)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync(ct);

    public async Task<Dictionary<int, int>> GetUnreadCountsAsync(int userId, CancellationToken ct = default) =>
        await context.ChatMessages
            .Where(m => m.RecipientId == userId && !m.IsRead)
            .GroupBy(m => m.SenderId)
            .Select(g => new { SenderId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.SenderId, x => x.Count, ct);

    public Task AddAsync(ChatMessage message, CancellationToken ct = default) =>
        context.ChatMessages.AddAsync(message, ct).AsTask();

    public void Remove(ChatMessage message) => context.ChatMessages.Remove(message);

    public async Task MarkConversationReadAsync(int userId, int otherUserId, DateTime readAt, CancellationToken ct = default)
    {
        var unread = await context.ChatMessages
            .Where(m => m.RecipientId == userId && m.SenderId == otherUserId && !m.IsRead)
            .ToListAsync(ct);

        foreach (var message in unread)
            message.MarkRead(readAt);
    }

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}