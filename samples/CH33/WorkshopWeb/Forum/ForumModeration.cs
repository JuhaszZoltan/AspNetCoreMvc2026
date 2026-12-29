using Microsoft.EntityFrameworkCore;
using WorkshopWeb.Data;
using WorkshopWeb.Models;

namespace WorkshopWeb.Forum;

// 32.5: rendben tartás: kitűzés, lezárás, törlés, bejelentések.
public class ForumModeration(ApplicationDbContext context, TimeProvider time)
{
    public async Task SetPinnedAsync(int topicId, bool isPinned)
    {
        await context.ForumTopics
            .Where(t => t.Id == topicId)
            .ExecuteUpdateAsync(set => set.SetProperty(t => t.IsPinned, isPinned));
    }

    public async Task SetClosedAsync(int topicId, bool isClosed)
    {
        await context.ForumTopics
            .Where(t => t.Id == topicId)
            .ExecuteUpdateAsync(set => set.SetProperty(t => t.IsClosed, isClosed));
    }

    // Megjelölés lesz belőle (17.3), a lomtárból visszahozható.
    public async Task DeleteTopicAsync(int topicId)
    {
        ForumTopic? topic = await context.ForumTopics.FindAsync(topicId);
        if (topic is not null)
        {
            context.ForumTopics.Remove(topic);
            await context.SaveChangesAsync();
        }
    }

    // false, ha nincs ilyen hozzászólás.
    public async Task<bool> ReportAsync(int postId, string userId, string reason)
    {
        if (!await context.ForumPosts.AnyAsync(p => p.Id == postId && p.RemovedAt == null))
        {
            return false;
        }
        context.ForumReports.Add(new ForumReport
        {
            PostId = postId,
            ReporterId = userId,
            Reason = reason,
            CreatedAt = time.GetLocalNow().DateTime
        });
        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Már jelezte. Neki ez is siker, a sorban egyszer elég.
            context.ChangeTracker.Clear();
        }
        return true;
    }

    // Hozzászólásonként egy sor, akárhányan jelezték. A legrégebb óta várakozó van elöl.
    public async Task<List<ReportRow>> GetOpenAsync()
    {
        List<ForumReport> reports = await OpenReports
            .AsNoTracking()
            .Include(r => r.Post).ThenInclude(p => p.Topic)
            .Include(r => r.Post).ThenInclude(p => p.Author)
            .OrderBy(r => r.CreatedAt)
            .ToListAsync();
        return reports
            .GroupBy(r => r.PostId)
            .Select(group => new ReportRow(group.Key,
                group.First().Post.Topic.Title,
                group.First().Post.Author.Nickname!,
                group.First().Post.Text,
                group.Select(r => r.Reason).ToList()))
            .ToList();
    }

    public async Task CloseAsync(int postId)
    {
        DateTime now = time.GetLocalNow().DateTime;
        await context.ForumReports
            .Where(r => r.PostId == postId && r.ClosedAt == null)
            .ExecuteUpdateAsync(set => set.SetProperty(r => r.ClosedAt, now));
    }

    // Amit közben a szerzője vagy egy másik munkatárs törölt, azzal már nincs dolgunk.
    private IQueryable<ForumReport> OpenReports => context.ForumReports
        .Where(r => r.ClosedAt == null && r.Post.RemovedAt == null);
}
