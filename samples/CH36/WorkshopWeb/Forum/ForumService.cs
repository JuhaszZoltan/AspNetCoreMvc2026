using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Forum;

// 32.3: írás a fórumba.
public class ForumService(ApplicationDbContext context, TimeProvider time)
{
    // Ennyi időnek kell eltelnie ugyanannak a szerzőnek két hozzászólása között.
    public static readonly TimeSpan Pause = TimeSpan.FromSeconds(20);

    // Eddig látszik a Szerkesztés gomb. A mentésre tíz perccel több jut:
    // aki az utolsó pillanatban kezdte el, annak a munkája se vesszen el.
    public static readonly TimeSpan EditTime = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan extraTime = TimeSpan.FromMinutes(10);

    private const string TooFast =
        "Várj egy kicsit: két hozzászólás között legalább 20 másodperc teljen el.";

    private DateTime Now => time.GetLocalNow().DateTime;

    public async Task<PostResult> CreateTopicAsync(string userId, TopicForm form)
    {
        if (!await context.ForumBoards.AnyAsync(b => b.Id == form.BoardId))
        {
            // A listában nincs ilyen, tehát nem az űrlapunk küldte.
            return PostResult.Fail("Válaszd ki, hová tartozik a téma.");
        }
        return await context.InTransactionAsync(async () =>
        {
            if (await FindRecentAsync(userId) is ForumPost recent)
            {
                // Dupla kattintás: ugyanez a téma már bent van.
                return recent.Topic.BoardId == form.BoardId && recent.Topic.Title == form.Title
                    && recent.Text == form.Text
                    ? new PostResult(recent.Id)
                    : PostResult.Fail(TooFast);
            }
            ForumPost post = new() { AuthorId = userId, Text = form.Text!, CreatedAt = Now };
            context.ForumTopics.Add(new ForumTopic
            {
                BoardId = form.BoardId!.Value,
                Title = form.Title!,
                AuthorId = userId,
                PostCount = 1,
                LastPostAt = post.CreatedAt,
                Posts = [post]
            });
            await context.SaveChangesAsync();
            return new PostResult(post.Id);
        });
    }

    public async Task<PostResult> ReplyAsync(int topicId, string userId, string text)
    {
        return await context.InTransactionAsync(async () =>
        {
            if (await FindRecentAsync(userId) is ForumPost recent)
            {
                // Szóról szóra ugyanaz: dupla kattintás volt, és az első már bent van.
                return recent.TopicId == topicId && recent.Text == text
                    ? new PostResult(recent.Id)
                    : PostResult.Fail(TooFast);
            }
            DateTime now = Now;
            // Egyetlen utasítás: megnézi, nyitva van-e, és lépteti a számlálót.
            // Ha közben lezárták, egy sort sem talál.
            int updated = await context.ForumTopics
                .Where(t => t.Id == topicId && !t.IsClosed)
                .ExecuteUpdateAsync(set => set
                    .SetProperty(t => t.PostCount, t => t.PostCount + 1)
                    .SetProperty(t => t.LastPostAt, now));
            if (updated == 0)
            {
                return PostResult.Fail("Ezt a témát közben lezárták.");
            }
            ForumPost post = new()
            {
                TopicId = topicId, AuthorId = userId, Text = text, CreatedAt = now
            };
            context.ForumPosts.Add(post);
            await context.SaveChangesAsync();
            return new PostResult(post.Id);
        });
    }

    // Csak a szerző szerkeszthet. A munkatárs sem: más szavait nem írjuk át.
    public async Task<ForumPost?> FindEditableAsync(int postId, string userId)
    {
        DateTime limit = Now - EditTime - extraTime;
        return await context.ForumPosts.FirstOrDefaultAsync(p =>
            p.Id == postId && p.AuthorId == userId && p.RemovedAt == null
            && p.CreatedAt > limit && !p.Topic.IsClosed);
    }

    public async Task EditAsync(ForumPost post, string text)
    {
        post.Text = text;
        post.EditedAt = Now;
        await context.SaveChangesAsync();
    }

    // A sajátját bárki törölheti, másét csak a munkatárs.
    public async Task<bool> RemoveAsync(int postId, string userId, bool isStaff)
    {
        DateTime now = Now;
        return await context.ForumPosts
            .Where(p => p.Id == postId && p.RemovedAt == null
                && (isStaff || p.AuthorId == userId))
            .ExecuteUpdateAsync(set => set
                .SetProperty(p => p.RemovedAt, now)
                .SetProperty(p => p.RemovedById, userId)
                // Amit a szerző töröl, az tényleg eltűnik. Amit a munkatárs,
                // annak a szövege megmarad: vita esetén meg kell tudni mutatni.
                .SetProperty(p => p.Text, p => p.AuthorId == userId ? "" : p.Text)) > 0;
    }

    // 32.6: az olvasó eddig a hozzászólásig jutott. Visszafelé nem lép.
    public async Task MarkReadAsync(int topicId, string userId, int postId)
    {
        IQueryable<ForumRead> marks = context.ForumReads
            .Where(r => r.TopicId == topicId && r.UserId == userId);
        if (!await marks.AnyAsync())
        {
            try
            {
                context.ForumReads.Add(new ForumRead
                {
                    TopicId = topicId, UserId = userId, LastPostId = postId
                });
                await context.SaveChangesAsync();
                return;
            }
            catch (DbUpdateException)
            {
                // Két lapon egyszerre nyitotta meg, és a másik már beszúrta.
                context.ChangeTracker.Clear();
            }
        }
        await marks.Where(r => r.LastPostId < postId)
            .ExecuteUpdateAsync(set => set.SetProperty(r => r.LastPostId, postId));
    }

    // 32.1: false, ha a becenév foglalt. Ezt az egyedi index mondja meg, nem egy előzetes
    // lekérdezés: két egyszerre érkező kérés közül így biztosan csak az egyik nyer.
    public async Task<bool> SetNicknameAsync(string userId, string nickname)
    {
        AppUser user = await context.Users.SingleAsync(u => u.Id == userId);
        user.Nickname = nickname;
        try
        {
            await context.SaveChangesAsync();
            return true;
        }
        catch (DbUpdateException)
        {
            context.ChangeTracker.Clear();
            return false;
        }
    }

    // A szerző utolsó hozzászólása, ha még nem telt le utána a várakozás.
    // A felhasználó sora a tranzakció végéig zárolva van (10.5): a dupla kattintás
    // második kérése megvárja az elsőt, és már látja a hozzászólását.
    private async Task<ForumPost?> FindRecentAsync(string userId)
    {
        await context.Users
            .FromSql($"SELECT * FROM AspNetUsers WITH (UPDLOCK) WHERE Id = {userId}")
            .AsNoTracking()
            .FirstAsync();
        DateTime limit = Now - Pause;
        return await context.ForumPosts
            .AsNoTracking()
            .Include(p => p.Topic)
            .Where(p => p.AuthorId == userId && p.CreatedAt > limit)
            .OrderByDescending(p => p.Id)
            .FirstOrDefaultAsync();
    }
}
