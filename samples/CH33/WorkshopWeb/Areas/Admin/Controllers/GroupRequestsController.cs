using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Models;
using WorkshopWeb.Services;

namespace WorkshopWeb.Areas.Admin.Controllers;

// 29.4: a beérkezett csoportos kérések.
[Area("Admin")]
[Authorize(Roles = RoleNames.Staff)]
public class GroupRequestsController(GroupRequestService requests) : Controller
{
    // GET: /admin/grouprequests
    public async Task<IActionResult> Index()
    {
        return View(await requests.GetSubmittedAsync());
    }
}
