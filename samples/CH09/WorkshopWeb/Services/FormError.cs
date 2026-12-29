namespace WorkshopWeb.Services;

// 8.1: a service így jelez hibát, mert a ModelState a controlleré.
// Field: a hibás mező neve; üres, ha a hiba az egész űrlapé.
public record FormError(string Field, string Message);
