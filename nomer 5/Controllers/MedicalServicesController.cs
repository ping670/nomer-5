using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nomer_5.Data;
using nomer_5.Models;

namespace nomer_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicalServicesController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MedicalService>>> GetAll() => await context.MedicalServices.ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<MedicalService>> GetById(int id)
    {
        var item = await context.MedicalServices.FindAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<MedicalService>> Create(MedicalService item)
    {
        context.MedicalServices.Add(item);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, MedicalService item)
    {
        if (id != item.Id) return BadRequest("Route id and payload id do not match.");
        if (!await context.MedicalServices.AnyAsync(x => x.Id == id)) return NotFound();

        context.Entry(item).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.MedicalServices.FindAsync(id);
        if (item is null) return NotFound();

        context.MedicalServices.Remove(item);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
