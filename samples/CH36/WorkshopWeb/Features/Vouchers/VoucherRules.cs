namespace WorkshopWeb.Features.Vouchers;

// 36.4–36.5: az átvett szabályok, tisztán: idő és adatbázis nélkül.
public record VoucherState(int Balance, DateTime ExpiresAt);

// A régi rendszer szabályai, ahogy tényleg működnek, nem ahogy emlékeznek rá.
// Forrás: UtalvanyController.Ellenorzes; összevetés: tools/compare.cs.
public static class VoucherRules
{
    private const int SmallestBalance = 500;
    private const int GraceDays = 30;

    public static VoucherState Check(Voucher voucher, DateTime now)
    {
        DateTime expiresAt = GetExpiry(voucher);
        int balance = voucher.Amount - voucher.Spent;
        if (balance < SmallestBalance || now >= expiresAt.AddDays(GraceDays))
        {
            balance = 0;
        }
        else if (now > expiresAt)
        {
            // Türelmi idő: még elfogadjuk, tíz százalék levonással.
            balance -= balance / 10;
        }
        return new VoucherState(balance, expiresAt);
    }

    // Sokan O betűt írnak nulla helyett.
    public static string NormalizeCode(string code)
    {
        return code.Trim().ToUpperInvariant().Replace('O', '0');
    }

    private static DateTime GetExpiry(Voucher voucher)
    {
        return voucher.Kind switch
        {
            // Céges. Szökőévnél egy nappal kevesebb, mint két év: a régi így számolja.
            "C" => voucher.IssuedAt.AddDays(730),
            // Karácsonyi: a második év január végéig.
            "K" => new DateTime(voucher.IssuedAt.Year + 2, 1, 31),
            _ => voucher.IssuedAt.AddYears(1)
        };
    }
}
