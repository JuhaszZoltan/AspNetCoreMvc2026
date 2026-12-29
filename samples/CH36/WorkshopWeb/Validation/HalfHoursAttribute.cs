using System.ComponentModel.DataAnnotations;

namespace WorkshopWeb.Validation;

// 5.3: saját szabály, a [Range]-hez hasonlóan bármelyik tulajdonságra kitehető.
public class HalfHoursAttribute : ValidationAttribute
{
    public HalfHoursAttribute()
        : base("Csak egész vagy fél óra adható meg, például 1,5.")
    {
    }

    public override bool IsValid(object? value)
    {
        // Az üres mező nem ennek az attribútumnak a dolga, hanem a [Required]-é.
        return value is not decimal hours || hours % 0.5m == 0;
    }
}
