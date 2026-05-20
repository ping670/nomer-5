using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nomer_5.Data;
using nomer_5.Models;

namespace nomer_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Room>>> GetAll() => await context.Rooms.ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Room>> GetById(int id)
    {
        var item = await context.Rooms.FindAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Room>> Create(Room item)
    {
        context.Rooms.Add(item);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Room item)
    {
        if (id != item.Id) return BadRequest("Route id and payload id do not match.");
        if (!await context.Rooms.AnyAsync(x => x.Id == id)) return NotFound();

        context.Entry(item).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.Rooms.FindAsync(id);
        if (item is null) return NotFound();

        context.Rooms.Remove(item);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
