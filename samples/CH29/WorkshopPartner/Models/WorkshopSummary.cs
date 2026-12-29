namespace WorkshopPartner.Models;

// 14.6: a kliens saját modellje.
// A Korong válaszából csak azt írjuk le, amire szükségünk van.
public record WorkshopSummary(int Id, string Title, DateTime StartsAt, int FreeSeats);

public record WorkshopPage(List<WorkshopSummary> Items, int TotalCount);
