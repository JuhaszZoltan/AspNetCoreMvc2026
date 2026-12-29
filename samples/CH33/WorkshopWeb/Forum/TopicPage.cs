namespace WorkshopWeb.Forum;

// 32.2: egy téma egy oldala.
public class TopicPage
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public int BoardId { get; set; }
    public string BoardName { get; set; } = "";
    public bool IsPinned { get; set; }
    public bool IsClosed { get; set; }
    public List<PostRow> Posts { get; set; } = [];
    public int PageNumber { get; set; }
    public int PageCount { get; set; }

    // A válasz űrlapja; hibánál benne marad, amit a látogató írt.
    public PostForm Reply { get; set; } = new();

    // null: a belépett olvasó még nem választott becenevet.
    public string? Nickname { get; set; }
}
