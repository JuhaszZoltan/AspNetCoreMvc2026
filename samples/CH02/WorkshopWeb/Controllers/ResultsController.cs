using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Data;

namespace WorkshopWeb.Controllers;

// 2.1: ugyanaz a controller szöveget, JSON-t, státuszkódot, átirányítást és fájlt is adhat
// vissza.
public class ResultsController : Controller
{
    public IActionResult Text() => Content("Szia, világ!");

    public IActionResult Data() => Json(SampleData.Workshops.First());

    public IActionResult Missing() => NotFound();

    public IActionResult Go() => RedirectToAction("Index", "Workshops");

    public IActionResult Calendar() => File(
        "BEGIN:VCALENDAR"u8.ToArray(), "text/calendar", "korong.ics");
}
