using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Models;

// 32.1: egy hozzászólás. A szöveg úgy van meg, ahogy a szerző beírta.
public class ForumPost
{
    public int Id { get; set; }

    public int TopicId { get; set; }
    public ForumTopic Topic { get; set; } = null!;

    public string AuthorId { get; set; } = "";
    public AppUser Author { get; set; } = null!;

    [MaxLength(4000)]
    public string Text { get; set; } = "";

    public DateTime CreatedAt { get; set; }
    public DateTime? EditedAt { get; set; }

    // Nem ISoftDelete: a helye a törlés után is látszik.
    public DateTime? RemovedAt { get; set; }
    public string? RemovedById { get; set; }
}
