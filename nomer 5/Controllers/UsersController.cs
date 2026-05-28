using Microsoft.AspNetCore.Mvc;
using nomer_5.Models;
using nomer_5.Services;

namespace nomer_5.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController(IUserService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<User>>> GetAll() => Ok(await service.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<User>> GetById(int id) => Ok(await service.GetByIdAsync(id));
}
