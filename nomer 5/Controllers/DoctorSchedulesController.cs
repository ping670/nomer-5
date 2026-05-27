using Microsoft.AspNetCore.Mvc;
using nomer_5.Models;
using nomer_5.Services;

namespace nomer_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorSchedulesController(IDoctorScheduleService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<DoctorSchedule>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<DoctorSchedule>> GetById(int id) => Ok(await service.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<DoctorSchedule>> Create(DoctorSchedule item)
    {
        await service.CreateAsync(item);
        return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, DoctorSchedule item)
    {
        await service.UpdateAsync(id, item);
        return NoContent();
    }

    [HttpPatch("{id:int}/block")]
    public async Task<IActionResult> Block(int id) => Ok(await service.BlockAsync(id));
}
