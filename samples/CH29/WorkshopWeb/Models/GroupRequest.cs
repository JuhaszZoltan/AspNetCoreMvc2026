using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Models;

// 29.4: a kérés és a piszkozata.
// Csoportos foglalkozás kérése. Amíg nincs elküldve, bármi hiányozhat belőle.
public class GroupRequest
{
    public int Id { get; set; }

    public string UserId { get; set; } = "";
    public AppUser User { get; set; } = null!;

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    public int? Headcount { get; set; }
    public DateOnly? Date { get; set; }

    [MaxLength(100)]
    public string? Organization { get; set; }

    [MaxLength(30)]
    public string? Phone { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }

    public DateTime UpdatedAt { get; set; }

    // null: piszkozat.
    public DateTime? SubmittedAt { get; set; }

    [Timestamp]
    public byte[] Version { get; set; } = [];
}
