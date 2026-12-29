using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Models;

// 32.6: meddig jutott a felhasználó egy témában?
[PrimaryKey(nameof(UserId), nameof(TopicId))]
public class ForumRead
{
    public string UserId { get; set; } = "";
    public AppUser User { get; set; } = null!;

    public int TopicId { get; set; }
    public ForumTopic Topic { get; set; } = null!;

    public int LastPostId { get; set; }
}
