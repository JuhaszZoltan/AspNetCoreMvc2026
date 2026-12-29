using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Forum;
using WorkshopWeb.Models;
using WorkshopWeb.Seo;

namespace WorkshopWeb.Controllers;

// 32.2–32.5: olvasni bárki tud, írni csak az, aki belépett.
public class ForumController(
    ForumQueries queries,
    ForumService forumService,
    ForumModeration moderation,
    UserManager<AppUser> userManager) : Controller
{
    // null, ha a látogató nem lépett be.
    private string? UserId => userManager.GetUserId(User);

    private bool IsStaff => User.IsInRole(RoleNames.Staff);

    // GET: /forum
    public async Task<IActionResult> Index()
    {
        ViewData["Latest"] = await queries.GetLatestAsync(UserId);
        return View(await queries.GetBoardsAsync());
    }

    // GET: /forum/board/2?page=3
    public async Task<IActionResult> Board(int id, int page = 1)
    {
        BoardPage? model = await queries.GetBoardAsync(id, page, UserId);
        return model is null ? NotFound() : View(model);
    }

    // GET: /forum/topic/12/repedezik-a-talam?page=2&quote=57
    [Route("forum/topic/{id:int}/{slug?}")]
    public async Task<IActionResult> Topic(int id, string? slug, int? page, int? quote)
    {
        TopicPage? model = await queries.GetTopicAsync(id, page ?? 1, UserId);
        if (model is null)
        {
            return NotFound();
        }
        if (slug != Slug.Create(model.Title))
        {
            // Mint a 31.1-ben: a régi vagy csonka cím az igazira visz.
            Response.Headers.CacheControl = "no-cache";
            return RedirectToActionPermanent(nameof(Topic),
                new { id, slug = Slug.Create(model.Title), page, quote });
        }
        if (UserId is string userId)
        {
            await forumService.MarkReadAsync(id, userId, model.Posts[^1].Id);
        }
        if (quote is int postId)
        {
            model.Reply.Text = await queries.GetQuoteAsync(postId, id);
        }
        return View(model);
    }

    // GET: /forum/post/57: a hozzászólás állandó címe
    public async Task<IActionResult> Post(int id)
    {
        PostPlace? place = await queries.FindPlaceAsync(id);
        if (place is null)
        {
            return NotFound();
        }
        // Az első oldal címében ne legyen ?page=1: az ugyanaz az oldal lenne más címen.
        int? page = place.PageNumber == 1 ? null : place.PageNumber;
        return RedirectToAction(nameof(Topic), "Forum",
            new { id = place.TopicId, slug = Slug.Create(place.Title), page },
            fragment: $"post-{id}");
    }

    // GET: /forum/unread/12: oda, ahol az olvasó abbahagyta
    [Authorize]
    public async Task<IActionResult> Unread(int id)
    {
        int? postId = await queries.FindFirstUnreadAsync(id, UserId!);
        return postId is null ? NotFound() : RedirectToAction(nameof(Post), new { id = postId });
    }

    // GET: /forum/create?boardId=2
    [Authorize]
    public async Task<IActionResult> Create(int? boardId)
    {
        if (await NeedsNicknameAsync())
        {
            return RedirectToAction(nameof(Nickname),
                new { returnUrl = Url.Action(nameof(Create), new { boardId }) });
        }
        return await ShowCreateAsync(new TopicForm { BoardId = boardId });
    }

    // POST: /forum/create
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create(TopicForm form)
    {
        if (await NeedsNicknameAsync())
        {
            return RedirectToAction(nameof(Nickname));
        }
        if (ModelState.IsValid)
        {
            PostResult result = await forumService.CreateTopicAsync(UserId!, form);
            if (result.PostId is int postId)
            {
                return RedirectToAction(nameof(Post), new { id = postId });
            }
            ModelState.AddModelError("", result.Error!);
        }
        return await ShowCreateAsync(form);
    }

    // POST: /forum/reply/12 (az id a témáé)
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Reply(int id, [Bind(Prefix = "Reply")] PostForm form)
    {
        if (await NeedsNicknameAsync())
        {
            return RedirectToAction(nameof(Nickname));
        }
        if (ModelState.IsValid)
        {
            PostResult result = await forumService.ReplyAsync(id, UserId!, form.Text!);
            if (result.PostId is int postId)
            {
                return RedirectToAction(nameof(Post), new { id = postId });
            }
            ModelState.AddModelError("", result.Error!);
        }
        // Az utolsó oldal: ott van a válasz helye.
        TopicPage? model = await queries.GetTopicAsync(id, int.MaxValue, UserId);
        if (model is null)
        {
            return NotFound();
        }
        model.Reply = form;
        return View(nameof(Topic), model);
    }

    // GET: /forum/edit/57
    [Authorize]
    public async Task<IActionResult> Edit(int id)
    {
        ForumPost? post = await forumService.FindEditableAsync(id, UserId!);
        return post is null ? NotFound() : View(new PostForm { Text = post.Text });
    }

    // POST: /forum/edit/57
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Edit(int id, PostForm form)
    {
        if (!ModelState.IsValid)
        {
            return View(form);
        }
        ForumPost? post = await forumService.FindEditableAsync(id, UserId!);
        if (post is null)
        {
            return NotFound();
        }
        await forumService.EditAsync(post, form.Text!);
        return RedirectToAction(nameof(Post), new { id });
    }

    // POST: /forum/remove/57
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Remove(int id)
    {
        return await forumService.RemoveAsync(id, UserId!, IsStaff)
            ? RedirectToAction(nameof(Post), new { id })
            : NotFound();
    }

    // GET: /forum/report/57
    [Authorize]
    public async Task<IActionResult> Report(int id)
    {
        return await queries.FindPlaceAsync(id) is null ? NotFound() : View();
    }

    // POST: /forum/report/57
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Report(
        int id, [Required, StringLength(300, MinimumLength = 3)] string? reason)
    {
        if (!ModelState.IsValid)
        {
            return View();
        }
        if (!await moderation.ReportAsync(id, UserId!, reason!))
        {
            return NotFound();
        }
        TempData["Message"] = "Köszönjük, egy munkatárs megnézi.";
        return RedirectToAction(nameof(Post), new { id });
    }

    // GET: /forum/nickname?returnUrl=/forum/create
    [Authorize]
    public async Task<IActionResult> Nickname(string? returnUrl)
    {
        AppUser user = (await userManager.GetUserAsync(User))!;
        return View(new NicknameForm { Nickname = user.Nickname, ReturnUrl = returnUrl });
    }

    // POST: /forum/nickname
    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Nickname(NicknameForm form)
    {
        if (ModelState.IsValid && !await forumService.SetNicknameAsync(UserId!, form.Nickname!))
        {
            ModelState.AddModelError(nameof(form.Nickname), "Ez a becenév már foglalt.");
        }
        if (!ModelState.IsValid)
        {
            return View(form);
        }
        return Url.IsLocalUrl(form.ReturnUrl)
            ? Redirect(form.ReturnUrl)
            : RedirectToAction(nameof(Index));
    }

    // POST: /forum/pin/12?value=true
    [HttpPost]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Pin(int id, bool value)
    {
        await moderation.SetPinnedAsync(id, value);
        return RedirectToAction(nameof(Topic), new { id });
    }

    // POST: /forum/close/12?value=true
    [HttpPost]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Close(int id, bool value)
    {
        await moderation.SetClosedAsync(id, value);
        return RedirectToAction(nameof(Topic), new { id });
    }

    // POST: /forum/deletetopic/12
    [HttpPost]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> DeleteTopic(int id)
    {
        await moderation.DeleteTopicAsync(id);
        TempData["Message"] = "A témát töröltük.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<bool> NeedsNicknameAsync()
    {
        return (await userManager.GetUserAsync(User))!.Nickname is null;
    }

    private async Task<IActionResult> ShowCreateAsync(TopicForm form)
    {
        ViewData["Boards"] = await queries.GetBoardsAsync();
        return View(form);
    }
}
