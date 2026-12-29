using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Files;

namespace WorkshopWeb.Controllers;

// 18.2: a képek a wwwroot mappán kívül vannak, ezen a címen kérhetők le.
public class ImagesController(IFileStorage storage) : Controller
{
    // GET: /images/3f2c….webp
    [Route("images/{name:regex(^[[0-9a-f]]{{32}}\\.webp$)}")]
    public IActionResult Show(string name)
    {
        Stream? stream = storage.OpenRead(name);
        if (stream is null)
        {
            return NotFound();
        }
        // Új képnek új a neve, ezért egy évig el lehet tenni.
        Response.Headers.CacheControl = "public,max-age=31536000,immutable";
        return File(stream, "image/webp");
    }
}
