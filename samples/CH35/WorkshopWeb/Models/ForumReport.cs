using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Models;

// 32.5: egy olvasó jelezte, hogy baj van egy hozzászólással.
[Index(nameof(PostId), nameof(ReporterId), IsUnique = true)]
public class ForumReport
{
    public int Id { get; set; }

    public int PostId { get; set; }
    public ForumPost Post { get; set; } = null!;

    public string ReporterId { get; set; } = "";
    public AppUser Reporter { get; set; } = null!;

    [MaxLength(300)]
    public string Reason { get; set; } = "";

    public DateTime CreatedAt { get; set; }

    // null: még senki nem nézte meg.
    public DateTime? ClosedAt { get; set; }
}
