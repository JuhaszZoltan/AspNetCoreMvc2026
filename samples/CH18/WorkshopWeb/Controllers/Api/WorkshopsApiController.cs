using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WorkshopWeb.Dtos;
using WorkshopWeb.Models;
using WorkshopWeb.Repositories;
using WorkshopWeb.Services;
using WorkshopWeb.ViewModels;

namespace WorkshopWeb.Controllers.Api;

// 14.1: ugyanaz a WorkshopService, de JSON-nal és státuszkódokkal felel.
[ApiController]
[Route("api/workshops")]
[SkipStatusCodePages]
public class WorkshopsApiController(WorkshopService workshopService) : ControllerBase
{
    // GET: /api/workshops?search=fest&pageNumber=2
    [HttpGet]
    public async Task<ActionResult<WorkshopPage>> GetPage(
        [FromQuery] WorkshopFilter filter, CancellationToken cancellationToken)
    {
        return await workshopService.SearchAsync(filter, cancellationToken);
    }

    // GET: /api/workshops/3
    [HttpGet("{id:int}")]
    public async Task<ActionResult<WorkshopDto>> GetOne(int id)
    {
        Workshop? workshop = await workshopService.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        return WorkshopDto.From(workshop);
    }

    // POST: /api/workshops
    [HttpPost]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<ActionResult<WorkshopDto>> Create(WorkshopFormViewModel form)
    {
        AddErrors(await workshopService.CheckAsync(form));
        if (!ModelState.IsValid)
        {
            return ValidationProblem();
        }
        Workshop workshop = await workshopService.CreateAsync(form);
        return CreatedAtAction(nameof(GetOne), new { id = workshop.Id },
            WorkshopDto.From(workshop));
    }

    // PUT: /api/workshops/3
    [HttpPut("{id:int}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Update(int id, WorkshopFormViewModel form)
    {
        Workshop? workshop = await workshopService.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        AddErrors(await workshopService.CheckAsync(form, id));
        if (!ModelState.IsValid)
        {
            return ValidationProblem();
        }
        if (!await workshopService.UpdateAsync(workshop, form))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict,
                detail: "Közben valaki más is módosította. Nyisd meg újra.");
        }
        return NoContent();
    }

    // DELETE: /api/workshops/3
    [HttpDelete("{id:int}")]
    [Authorize(Roles = RoleNames.Staff)]
    public async Task<IActionResult> Delete(int id)
    {
        Workshop? workshop = await workshopService.FindAsync(id);
        if (workshop is null)
        {
            return NotFound();
        }
        if (!await workshopService.DeleteAsync(workshop))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict,
                detail: "Nem törölhető: már van rá jelentkező.");
        }
        return NoContent();
    }

    private void AddErrors(List<FormError> errors)
    {
        foreach (FormError error in errors)
        {
            ModelState.AddModelError(error.Field, error.Message);
        }
    }
}
