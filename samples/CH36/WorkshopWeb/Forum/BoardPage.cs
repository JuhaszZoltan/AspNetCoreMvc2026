namespace WorkshopWeb.Forum;

// 32.2: a témák egy oldala.
public class BoardPage
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public List<TopicRow> Topics { get; set; } = [];
    public int PageNumber { get; set; }
    public int PageCount { get; set; }
}
