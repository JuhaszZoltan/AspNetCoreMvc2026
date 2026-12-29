using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Models;

// 32.1: a témának csak címe van; az első szöveg is hozzászólás.
public class ForumTopic : ISoftDelete
{
    public int Id { get; set; }

    public int BoardId { get; set; }
    public ForumBoard Board { get; set; } = null!;

    [MaxLength(120)]
    public string Title { get; set; } = "";

    public string AuthorId { get; set; } = "";
    public AppUser Author { get; set; } = null!;

    // A munkatárs tűzi ki és zárja le.
    public bool IsPinned { get; set; }
    public bool IsClosed { get; set; }

    // A lista minden sorában kellenek, ezért nem számoljuk, hanem vezetjük.
    public int PostCount { get; set; }
    public DateTime LastPostAt { get; set; }

    public DateTime? DeletedAt { get; set; }

    public List<ForumPost> Posts { get; set; } = [];
}
