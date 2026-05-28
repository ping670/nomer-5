using Microsoft.AspNetCore.Mvc;
using nomer_5.Models;
using nomer_5.Services;

namespace nomer_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController(IDoctorService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Doctor>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Doctor>> GetById(int id) => Ok(await service.GetByIdAsync(id));

    [HttpGet("by-specialty/{specialtyId:int}")]
    public async Task<ActionResult<IEnumerable<Doctor>>> GetBySpecialty(int specialtyId)
    {
        return Ok(await service.GetBySpecialtyAsync(specialtyId));
    }

    [HttpGet("{id:int}/appointments")]
    public async Task<ActionResult<IEnumerable<Appointment>>> GetAppointments(int id)
    {
        return Ok(await service.GetAppointmentsAsync(id));
    }

    [HttpGet("{id:int}/schedule")]
    public async Task<ActionResult<IEnumerable<DoctorSchedule>>> GetScheduleForDate(int id, [FromQuery] DateOnly date)
    {
        return Ok(await service.GetScheduleForDateAsync(id, date));
    }

    [HttpGet("{id:int}/free-slots")]
    public async Task<ActionResult<IEnumerable<TimeOnly>>> GetFreeSlots(int id, [FromQuery] DateOnly date)
    {
        return Ok(await service.GetFreeSlotsAsync(id, date));
    }

    [HttpPost]
    public async Task<ActionResult<Doctor>> Create(Doctor item)
    {
        await service.CreateAsync(item);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Doctor item)
    {
        await service.UpdateAsync(id, item);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await service.DeactivateAsync(id);
        return NoContent();
    }
}
