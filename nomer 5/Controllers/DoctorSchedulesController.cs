using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nomer_5.Data;
using nomer_5.Models;

namespace nomer_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorSchedulesController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DoctorSchedule>>> GetAll() => await context.DoctorSchedules.ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DoctorSchedule>> GetById(int id)
    {
        var item = await context.DoctorSchedules.FindAsync(id);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<DoctorSchedule>> Create(DoctorSchedule item)
    {
        context.DoctorSchedules.Add(item);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, DoctorSchedule item)
    {
        if (id != item.Id) return BadRequest("Route id and payload id do not match.");
        if (!await context.DoctorSchedules.AnyAsync(x => x.Id == id)) return NotFound();

        context.Entry(item).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await context.DoctorSchedules.FindAsync(id);
        if (item is null) return NotFound();

        context.DoctorSchedules.Remove(item);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
