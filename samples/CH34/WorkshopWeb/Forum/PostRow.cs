namespace WorkshopWeb.Forum;

// 32.2: egy hozzászólás, ahogy az oldalon megjelenik.
public class PostRow
{
    public int Id { get; set; }
    public string AuthorName { get; set; } = "";
    public bool IsByStaff { get; set; }
    public bool IsOwn { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? EditedAt { get; set; }

    // null, ha törölték: a szöveg el sem hagyja az adatbázist.
    public string? Text { get; set; }

    // 32.5: a szerkesztés határideje még nem járt le.
    public bool CanEdit { get; set; }
}
