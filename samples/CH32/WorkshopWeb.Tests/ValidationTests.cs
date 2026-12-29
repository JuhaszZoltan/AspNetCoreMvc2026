using System.ComponentModel.DataAnnotations;
using WorkshopWeb.Validation;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Tests;

// 11.1: adatbázis és web nélkül, ezek a leggyorsabb tesztek.
public class ValidationTests
{
    [Theory]
    [InlineData(0.5, true)]
    [InlineData(1, true)]
    [InlineData(2.5, true)]
    [InlineData(1.25, false)]
    [InlineData(2.4, false)]
    public void HalfHours_AcceptsOnlyHalfSteps(double hours, bool expected)
    {
        HalfHoursAttribute attribute = new();

        bool isValid = attribute.IsValid((decimal)hours);

        Assert.Equal(expected, isValid);
    }

    [Theory]
    [InlineData(18, 3, true)]
    [InlineData(18, 3.5, false)]
    [InlineData(20.5, 0.5, true)]
    public void Form_MustEndBeforeClosing(
        double startHour, double hours, bool expected)
    {
        WorkshopFormViewModel form = CreateForm();
        form.StartsAt = new DateTime(2027, 3, 1).AddHours(startHour);
        form.DurationHours = (decimal)hours;

        List<ValidationResult> errors = Validate(form);

        Assert.Equal(expected, errors.Count == 0);
    }

    [Fact]
    public void Form_WithoutTitle_HasOneError()
    {
        WorkshopFormViewModel form = CreateForm();
        form.Title = null;

        List<ValidationResult> errors = Validate(form);

        ValidationResult error = Assert.Single(errors);
        Assert.Equal("A cím megadása kötelező.", error.ErrorMessage);
    }

    // Hibátlan űrlap: minden teszt csak azt rontja el, amit vizsgál.
    private static WorkshopFormViewModel CreateForm()
    {
        return new WorkshopFormViewModel
        {
            Title = "Tesztfoglalkozás",
            Description = "Leírás",
            CategoryId = 1,
            StartsAt = new DateTime(2027, 3, 1, 17, 0, 0),
            DurationHours = 2,
            Capacity = 10,
            Price = 5000
        };
    }

    private static List<ValidationResult> Validate(WorkshopFormViewModel form)
    {
        List<ValidationResult> errors = [];
        Validator.TryValidateObject(form, new ValidationContext(form),
            errors, validateAllProperties: true);
        return errors;
    }
}
