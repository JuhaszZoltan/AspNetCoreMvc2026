using System.Security.Claims;
using WorkshopWeb.Data;

namespace WorkshopWeb.Authorization;

// 34.1: a felület az adatrétegé, a megvalósítás a webes rétegé.
public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public string? Id =>
        accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
}
