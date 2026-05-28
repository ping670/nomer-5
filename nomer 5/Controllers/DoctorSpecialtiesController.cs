using Microsoft.AspNetCore.Mvc;
using nomer_5.Models;
using nomer_5.Services;

namespace nomer_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorSpecialtiesController(IDoctorSpecialtyService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DoctorSpecialty>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{doctorId:int}/{specialtyId:int}")]
    public async Task<ActionResult<DoctorSpecialty>> GetById(int doctorId, int specialtyId) => Ok(await service.GetByIdAsync(doctorId, specialtyId));

    [HttpPost]
    public async Task<ActionResult<DoctorSpecialty>> Create(DoctorSpecialty item)
    {
        await service.CreateAsync(item);
        return CreatedAtAction(nameof(GetById), new { doctorId = item.DoctorId, specialtyId = item.SpecialtyId }, item);
    }

    [HttpPut("{doctorId:int}/{specialtyId:int}")]
    public async Task<IActionResult> Update(int doctorId, int specialtyId, DoctorSpecialty item)
    {
        await service.UpdateAsync(doctorId, specialtyId, item);
        return NoContent();
    }

    [HttpDelete("{doctorId:int}/{specialtyId:int}")]
    public async Task<IActionResult> Delete(int doctorId, int specialtyId)
    {
        await service.DeleteAsync(doctorId, specialtyId);
        return NoContent();
    }
}
