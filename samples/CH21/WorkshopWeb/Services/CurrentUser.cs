using System.Security.Claims;

namespace WorkshopWeb.Services;

// 17.3: a bejelentkezett felhasználó azonosítója a kérésből.
public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public string? Id =>
        accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
}
