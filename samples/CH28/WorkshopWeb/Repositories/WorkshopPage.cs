using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Repositories;

// 13.2: a keresés eredménye.
// A keresés egy oldala, és amit a lapozóhoz tudni kell.
public record WorkshopPage(
    List<WorkshopListItem> Items, int TotalCount, int PageNumber, int PageCount);
