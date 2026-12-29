using System.Globalization;
using WorkshopWeb.Features.Vouchers;

namespace WorkshopWeb.Tests;

// 34.5: a régi rendszer viselkedése tesztekben rögzítve.
// Ezt csinálta a régi rendszer 2026 decemberében. Nem biztos, hogy ez a helyes:
// ha egy sor változik, az döntés, nem hibajavítás.
public class VoucherRulesTests
{
    [Theory]
    [InlineData("N", "2024-03-10", "2025-03-10")]
    [InlineData("C", "2024-01-15", "2026-01-14")]
    [InlineData("C", "2025-01-15", "2027-01-15")]
    [InlineData("K", "2024-12-20", "2026-01-31")]
    [InlineData("K", "2024-01-02", "2026-01-31")]
    public void Check_ExpiryDependsOnKind(string kind, string issued, string expected)
    {
        VoucherState state = VoucherRules.Check(Create(kind, issued, 5000), At("2024-02-01"));

        Assert.Equal(At(expected), state.ExpiresAt);
    }

    [Theory]
    [InlineData(500, 500)]
    [InlineData(499, 0)]
    [InlineData(-190, 0)]
    public void Check_SmallBalance_IsLost(int balance, int expected)
    {
        VoucherState state =
            VoucherRules.Check(Create("N", "2025-03-10", balance), At("2025-04-01"));

        Assert.Equal(expected, state.Balance);
    }

    [Theory]
    [InlineData("2026-03-10T00:00", 5555)]
    // A lejárat napján, nyitás után: már levonással!
    [InlineData("2026-03-10T09:00", 5000)]
    [InlineData("2026-04-08T23:59", 5000)]
    [InlineData("2026-04-09T00:00", 0)]
    public void Check_AroundExpiry_GraceThenNothing(string now, int expected)
    {
        VoucherState state = VoucherRules.Check(Create("N", "2025-03-10", 5555), At(now));

        Assert.Equal(expected, state.Balance);
    }

    [Theory]
    [InlineData(" u00074 ")]
    [InlineData("UOOO74")]
    public void NormalizeCode_ForgivesTypos(string code)
    {
        Assert.Equal("U00074", VoucherRules.NormalizeCode(code));
    }

    private static Voucher Create(string kind, string issued, int balance)
    {
        return new Voucher
        {
            Kind = kind,
            IssuedAt = At(issued),
            Amount = 10_000,
            Spent = 10_000 - balance
        };
    }

    private static DateTime At(string text)
    {
        return DateTime.Parse(text, CultureInfo.InvariantCulture);
    }
}
