using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using traiing_alloc_backend.DTOs;
using traiing_alloc_backend.Repositories;

namespace traiing_alloc_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public UsersController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpGet("employees")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<UserDto>>> GetEmployees()
    {
        var employees = await _userRepository.GetAllEmployeesAsync();
        return Ok(employees.Select(e => new UserDto
        {
            Id = e.Id,
            Email = e.Email,
            Name = e.Name,
            Role = e.Role.ToString()
        }));
    }
}
