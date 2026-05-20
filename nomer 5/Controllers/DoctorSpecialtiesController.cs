using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using nomer_5.Data;
using nomer_5.Models;

namespace nomer_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorSpecialtiesController(AppDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DoctorSpecialty>>> GetAll() =>
        await context.DoctorSpecialties.Include(x => x.Doctor).Include(x => x.Specialty).ToListAsync();

    [HttpGet("{doctorId:int}/{specialtyId:int}")]
    public async Task<ActionResult<DoctorSpecialty>> GetById(int doctorId, int specialtyId)
    {
        var item = await context.DoctorSpecialties.FindAsync(doctorId, specialtyId);
        return item is null ? NotFound() : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<DoctorSpecialty>> Create(DoctorSpecialty item)
    {
        context.DoctorSpecialties.Add(item);
        await context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { doctorId = item.DoctorId, specialtyId = item.SpecialtyId }, item);
    }

    [HttpPut("{doctorId:int}/{specialtyId:int}")]
    public async Task<IActionResult> Update(int doctorId, int specialtyId, DoctorSpecialty item)
    {
        if (doctorId != item.DoctorId || specialtyId != item.SpecialtyId) return BadRequest("Route and payload keys do not match.");
        if (!await context.DoctorSpecialties.AnyAsync(x => x.DoctorId == doctorId && x.SpecialtyId == specialtyId)) return NotFound();

        context.Entry(item).State = EntityState.Modified;
        await context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{doctorId:int}/{specialtyId:int}")]
    public async Task<IActionResult> Delete(int doctorId, int specialtyId)
    {
        var item = await context.DoctorSpecialties.FindAsync(doctorId, specialtyId);
        if (item is null) return NotFound();

        context.DoctorSpecialties.Remove(item);
        await context.SaveChangesAsync();
        return NoContent();
    }
}
