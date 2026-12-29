namespace WorkshopWeb.Queries;

// 17.5: ablakfüggvénnyel számolt sor.
// Total: az év elejétől. Change: az előző hónaphoz képest.
public record MonthlyIncome(int Month, int Bookings, int Seats,
    int Income, int Total, int? Change);
