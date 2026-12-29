using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Validation;

// 29.4: saját szabály, paraméterrel.
// A dátum legalább ennyi nappal a mai nap után legyen.
public class DaysAheadAttribute(int days) : ValidationAttribute
{
    public override bool IsValid(object? value)
    {
        return value is not DateOnly date
            || date >= DateOnly.FromDateTime(DateTime.Today.AddDays(days));
    }
}
