namespace WorkshopWeb.Forum;

// 32.2: egy téma a listában.
public class TopicRow
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public string AuthorName { get; set; } = "";
    public bool IsPinned { get; set; }
    public bool IsClosed { get; set; }
    public int ReplyCount { get; set; }
    public DateTime LastPostAt { get; set; }

    // 32.6: van-e benne új a mostani olvasónak?
    public bool IsUnread { get; set; }
}
