using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using WorkshopWeb.Chat;
using WorkshopWeb.Models;
using WorkshopWeb.Options;

namespace WorkshopWeb.Controllers;

// 33.2: az üzenetek oldalai. JavaScript nélkül is működnek, csak nem frissülnek maguktól.
[Authorize]
public class MessagesController(
    ChatQueries queries, ChatService chatService, UserManager<AppUser> userManager) : Controller
{
    private string UserId => userManager.GetUserId(User)!;

    // GET: /messages
    public async Task<IActionResult> Index()
    {
        return View(await queries.GetListAsync(UserId));
    }

    // GET: /messages/5?before=120
    [Route("messages/{id:int}", Name = "Conversation")]
    public async Task<IActionResult> Conversation(int id, int? before)
    {
        ConversationPage? page = await queries.GetPageAsync(id, UserId, before);
        if (page is null)
        {
            return NotFound();
        }
        if (!page.IsOlderPart && page.Messages.Count > 0)
        {
            await chatService.MarkReadAsync(id, UserId, page.Messages[^1].Id);
        }
        return View(page);
    }

    // POST: /messages/start?postId=57: üzenet egy fórumos hozzászólás szerzőjének
    [HttpPost]
    public async Task<IActionResult> Start(int postId)
    {
        int? id = await chatService.StartAsync(UserId, postId);
        return id is null ? NotFound() : RedirectToRoute("Conversation", new { id });
    }

    // POST: /messages/send/5
    [HttpPost]
    [EnableRateLimiting(RateLimits.Messages)]
    public async Task<IActionResult> Send(int id, MessageForm form)
    {
        if (ModelState.IsValid)
        {
            SendResult result = await chatService.SendAsync(id, UserId, form);
            if (result.Message is not null)
            {
                return RedirectToRoute("Conversation", new { id });
            }
            ModelState.AddModelError("", result.Error ?? "Nincs ilyen beszélgetés.");
        }
        ConversationPage? page = await queries.GetPageAsync(id, UserId, before: null);
        if (page is null)
        {
            return NotFound();
        }
        page.Form = form;
        return View(nameof(Conversation), page);
    }

    // POST: /messages/block/5?value=true
    [HttpPost]
    public async Task<IActionResult> Block(int id, bool value)
    {
        return await chatService.SetBlockedAsync(id, UserId, value)
            ? RedirectToRoute("Conversation", new { id })
            : NotFound();
    }
}
