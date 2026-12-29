using WorkshopWeb.Models;

namespace WorkshopWeb.ViewModels;

// 30.1: a rendelés, és hogy a nézője jóváhagyhatja-e.
public record PurchaseDetailsViewModel(Purchase Purchase, bool CanApprove);
