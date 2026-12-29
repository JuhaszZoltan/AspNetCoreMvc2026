using WorkshopWeb.Models;

namespace WorkshopWeb.Dtos;

// 14.1: az API válasza.
// Ami a szerkesztőhöz kell. A jelentkezők és a kategória objektuma nincs benne.
public record WorkshopDto(
    int Id,
    string Title,
    string Description,
    int CategoryId,
    DateTime StartsAt,
    decimal DurationHours,
    int Capacity,
    int Price,
    bool IsForBeginners,
    byte[] Version)
{
    public static WorkshopDto From(Workshop workshop)
    {
        return new WorkshopDto(workshop.Id, workshop.Title, workshop.Description,
            workshop.CategoryId, workshop.StartsAt, workshop.DurationHours,
            workshop.Capacity, workshop.Price, workshop.IsForBeginners,
            workshop.Version);
    }
}
