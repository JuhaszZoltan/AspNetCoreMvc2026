using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WorkshopWeb.Features.Vouchers;

// 34.4: az első átvett oldal.
public class VouchersController(LegacyContext context, TimeProvider time) : Controller
{
    // A régi címen, mert a kinyomtatott utalványokon ez a QR-kód.
    [HttpGet("/utalvany/ellenorzes")]
    public async Task<IActionResult> Check([FromQuery(Name = "kod")] string? code)
    {
        VoucherViewModel model = new() { Code = code };
        if (string.IsNullOrWhiteSpace(code))
        {
            model.Message = "Add meg a kódot!";
            return Show(model);
        }

        string normalized = VoucherRules.NormalizeCode(code);
        Voucher? voucher = await context.Vouchers.AsNoTracking()
            .FirstOrDefaultAsync(v => v.Code == normalized);
        if (voucher is null)
        {
            model.Message = "Nincs ilyen utalvány.";
            return Show(model);
        }

        model.State = VoucherRules.Check(voucher, time.GetLocalNow().DateTime);
        model.Message = model.State.Balance == 0
            ? "Már nem használható fel."
            : "Felhasználható.";
        return Show(model);
    }

    private ViewResult Show(VoucherViewModel model)
    {
        return View("~/Features/Vouchers/Check.cshtml", model);
    }
}

public class VoucherViewModel
{
    public string? Code { get; set; }
    public string Message { get; set; } = "";
    public VoucherState? State { get; set; }
}
