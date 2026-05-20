using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nomer_5.Data;
using nomer_5.Models;

namespace nomer_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VisitNotesController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<VisitNote>>> GetAll() => await context.VisitNotes.ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<VisitNote>> GetById(int id)
    {
        var item = await context.VisitNotes.FindAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<VisitNote>> Create(VisitNote item)
    {
        if (!await context.Appointments.AnyAsync(x => x.Id == item.AppointmentId))
            return BadRequest("Referenced appointment does not exist.");

        if (item.CreatedByUserId is not null && !await context.Users.AnyAsync(x => x.Id == item.CreatedByUserId))
            return BadRequest("Referenced user does not exist.");

        context.VisitNotes.Add(item);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, VisitNote item)
    {
        if (id != item.Id) return BadRequest("Route id and payload id do not match.");
        if (!await context.VisitNotes.AnyAsync(x => x.Id == id)) return NotFound();

        context.Entry(item).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.VisitNotes.FindAsync(id);
        if (item is null) return NotFound();

        context.VisitNotes.Remove(item);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
