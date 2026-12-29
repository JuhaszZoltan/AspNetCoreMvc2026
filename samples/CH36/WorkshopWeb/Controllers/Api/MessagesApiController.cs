using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WorkshopWeb.Chat;
using WorkshopWeb.Models;
using WorkshopWeb.Options;

namespace WorkshopWeb.Controllers.Api;

// 33.3: ugyanaz a ChatService a nyitott oldal szkriptjének.
[ApiController]
[Route("api/messages")]
[Authorize]
[SkipStatusCodePages]
public class MessagesApiController(
    ChatQueries queries, ChatService chatService,
    UserManager<AppUser> userManager) : ControllerBase
{
    private string UserId => userManager.GetUserId(User)!;

    // GET: /api/messages/unread
    [HttpGet("unread")]
    public async Task<ActionResult<int>> CountUnread()
    {
        return await queries.CountUnreadAsync(UserId);
    }

    // GET: /api/messages/5?after=120: ami a szakadás alatt érkezett
    [HttpGet("{id:int}")]
    public async Task<ActionResult<List<MessageRow>>> GetAfter(int id, int after)
    {
        return await queries.GetAfterAsync(id, UserId, after);
    }

    // POST: /api/messages/5
    [HttpPost("{id:int}")]
    [EnableRateLimiting(RateLimits.Messages)]
    public async Task<ActionResult<MessageRow>> Send(int id, MessageForm form)
    {
        SendResult result = await chatService.SendAsync(id, UserId, form);
        if (result.Message is not null)
        {
            return result.Message;
        }
        return result.Error is null
            ? NotFound()
            : Problem(statusCode: StatusCodes.Status403Forbidden, detail: result.Error);
    }

    // PUT: /api/messages/5/read
    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> MarkRead(int id, [FromBody] int messageId)
    {
        await chatService.MarkReadAsync(id, UserId, messageId);
        return NoContent();
    }
}
