using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nomer_5.Data;
using nomer_5.Models;

namespace nomer_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SpecialtiesController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Specialty>>> GetAll() => await context.Specialties.ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Specialty>> GetById(int id)
    {
        var item = await context.Specialties.FindAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Specialty>> Create(Specialty item)
    {
        context.Specialties.Add(item);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Specialty item)
    {
        if (id != item.Id) return BadRequest("Route id and payload id do not match.");
        if (!await context.Specialties.AnyAsync(x => x.Id == id)) return NotFound();

        context.Entry(item).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.Specialties.FindAsync(id);
        if (item is null) return NotFound();

        context.Specialties.Remove(item);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
