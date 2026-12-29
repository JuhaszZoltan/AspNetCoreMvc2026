namespace WorkshopWeb.Events;

// 32.4: felszabadult hely.
// Múlt időben: már megtörtént, nem lehet visszautasítani.
// A küldő a foglalkozás sorát zárolva tartja, amíg a figyelők futnak.
public record SeatsFreed(int WorkshopId, int Seats);
