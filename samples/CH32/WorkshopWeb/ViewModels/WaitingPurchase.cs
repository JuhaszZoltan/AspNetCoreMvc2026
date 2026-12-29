using WorkshopWeb.Models;

namespace WorkshopWeb.ViewModels;

// 30.2: egy várakozó rendelés a listában.
public record WaitingPurchase(Purchase Purchase, bool CanApprove);
