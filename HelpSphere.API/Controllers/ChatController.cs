using System.Security.Claims;
using HelpSphere.Application.DTOs.Chat;
using HelpSphere.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HelpSphere.Api.Controllers;

[ApiController]
[Route("api/chat")]
[Authorize]
public class ChatController(ChatService chatService) : ControllerBase
{
    private int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet("conversations")]
    [Authorize(Roles = "Administrator,Staff")]
    public async Task<ActionResult<List<ConversationSummaryDto>>> GetConversations(CancellationToken ct) =>
        Ok(await chatService.GetConversationsAsync(CurrentUserId, ct));

    [HttpGet("conversations/{otherUserId:int}/messages")]
    [Authorize(Roles = "Administrator,Staff")]
    public async Task<ActionResult<List<ChatMessageDto>>> GetMessages(int otherUserId, CancellationToken ct) =>
        Ok(await chatService.GetConversationAsync(CurrentUserId, otherUserId, ct));

    [HttpPost("messages")]
    [Authorize(Roles = "Administrator,Staff")]
    public async Task<ActionResult<ChatMessageDto>> SendMessage(SendMessageRequest request, CancellationToken ct) =>
        Ok(await chatService.SendMessageAsync(CurrentUserId, request, ct));

    [HttpPost("conversations/{otherUserId:int}/read")]
    [Authorize(Roles = "Administrator,Staff")]
    public async Task<IActionResult> MarkRead(int otherUserId, CancellationToken ct)
    {
        await chatService.MarkConversationReadAsync(CurrentUserId, otherUserId, ct);
        return NoContent();
    }

    [HttpDelete("messages/{messageId:int}")]
    [Authorize(Roles = "Administrator,Staff")]
    public async Task<IActionResult> DeleteMessage(int messageId, CancellationToken ct)
    {
        await chatService.DeleteMessageAsync(CurrentUserId, messageId, ct);
        return NoContent();
    }

    [HttpDelete("conversations/{otherUserId:int}")]
    [Authorize(Roles = "Administrator,Staff")]
    public async Task<IActionResult> DeleteConversation(int otherUserId, CancellationToken ct)
    {
        await chatService.DeleteConversationAsync(CurrentUserId, otherUserId, ct);
        return NoContent();
    }

    // Ticket-scoped chat — open to any authenticated user (Customer included).
    [HttpGet("tickets/{ticketId:int}/messages")]
    public async Task<ActionResult<List<ChatMessageDto>>> GetTicketMessages(int ticketId, CancellationToken ct) =>
        Ok(await chatService.GetTicketConversationAsync(CurrentUserId, ticketId, ct));

    [HttpPost("tickets/{ticketId:int}/messages")]
    public async Task<ActionResult<ChatMessageDto>> SendTicketMessage(int ticketId, SendTicketMessageRequest request, CancellationToken ct) =>
    Ok(await chatService.SendTicketMessageAsync(CurrentUserId, ticketId, request, ct));
}