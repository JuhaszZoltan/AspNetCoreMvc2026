using HousesWeb.Models;

namespace HousesWeb.Tenancy;

// 35.3: a kérés háza.
// Melyik háznak dolgozik ez a kérés? Kérésenként egy példány.
public class CurrentTenant
{
    private Tenant? tenant;

    // Ha senki nem mondta meg, az hiba. Nem „mindenki adata”.
    public int Id => Get().Id;

    public string Name => Get().Name;

    public void Set(Tenant value)
    {
        if (tenant is not null && tenant.Id != value.Id)
        {
            throw new InvalidOperationException("Egy kérésen belül nem lehet házat váltani.");
        }
        tenant = value;
    }

    private Tenant Get()
    {
        return tenant ?? throw new InvalidOperationException("Nincs kiválasztott ház.");
    }
}
