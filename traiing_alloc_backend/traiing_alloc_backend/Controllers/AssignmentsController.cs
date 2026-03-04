using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using traiing_alloc_backend.DTOs;
using traiing_alloc_backend.Models;
using traiing_alloc_backend.Services;

namespace traiing_alloc_backend.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AssignmentsController : ControllerBase
{
    private readonly IAssignmentService _assignmentService;

    public AssignmentsController(IAssignmentService assignmentService)
    {
        _assignmentService = assignmentService;
    }

    private int GetUserId() => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string GetUserRole() => User.FindFirstValue(ClaimTypes.Role)!;

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<AssignmentDto>>> GetAllAssignments()
    {
        var assignments = await _assignmentService.GetAllAssignmentsAsync();
        return Ok(assignments);
    }

    [HttpGet("my-courses")]
    public async Task<ActionResult<IEnumerable<AssignmentDto>>> GetMyCourses()
    {
        var userId = GetUserId();
        var assignments = await _assignmentService.GetEmployeeAssignmentsAsync(userId);
        return Ok(assignments);
    }

    [HttpGet("employee/{employeeId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<AssignmentDto>>> GetEmployeeCourses(int employeeId)
    {
        var assignments = await _assignmentService.GetEmployeeAssignmentsAsync(employeeId);
        return Ok(assignments);
    }

    [HttpGet("email/{email}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<AssignmentDto>>> GetAssignmentsByEmail(string email)
    {
        try
        {
            var assignments = await _assignmentService.GetAssignmentsByEmailAsync(email);
            return Ok(assignments);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("by-email")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AssignmentDto>> CreateAssignmentByEmail([FromBody] CreateAssignmentByEmailDto dto)
    {
        try
        {
            var assignment = await _assignmentService.UpdateAssignmentByEmailAsync(dto.Email, dto.CourseId);
            return Ok(assignment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("by-user/{userId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AssignmentDto>> CreateAssignmentByUserId(int userId, [FromBody] CreateAssignmentByUserIdDto dto)
    {
        try
        {
            var assignment = await _assignmentService.UpdateAssignmentByUserIdAsync(userId, dto.CourseId);
            return Ok(assignment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("bulk/by-email")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<AssignmentDto>>> CreateAssignmentsBulkByEmail([FromBody] CreateAssignmentsBulkByEmailDto dto)
    {
        try
        {
            var assignments = await _assignmentService.UpdateAssignmentsBulkAsync(dto.Email, dto.CourseIds);
            return Ok(assignments);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("bulk/by-user/{userId}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IEnumerable<AssignmentDto>>> CreateAssignmentsBulkByUserId(int userId, [FromBody] CreateAssignmentsBulkByUserIdDto dto)
    {
        try
        {
            var assignments = await _assignmentService.UpdateAssignmentsBulkByUserIdAsync(userId, dto.CourseIds);
            return Ok(assignments);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AssignmentDto>> CreateAssignment([FromBody] CreateAssignmentDto dto)
    {
        try
        {
            var assignment = await _assignmentService.CreateAssignmentAsync(dto);
            return CreatedAtAction(nameof(GetAllAssignments), new { id = assignment.Id }, assignment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<AssignmentDto>> UpdateAssignment(int id, [FromBody] UpdateAssignmentDto dto)
    {
        try
        {
            var assignment = await _assignmentService.UpdateAssignmentAsync(id, dto);
            if (assignment == null)
                return NotFound(new { message = "Assignment not found" });
            return Ok(assignment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> RemoveAssignment(int id)
    {
        var result = await _assignmentService.RemoveAssignmentAsync(id);
        if (!result)
            return NotFound(new { message = "Assignment not found" });
        return NoContent();
    }

    [HttpPut("{id}/status")]
    public async Task<ActionResult<AssignmentDto>> UpdateStatus(int id, [FromBody] UpdateStatusDto dto)
    {
        try
        {
            var userId = GetUserId();
            var assignment = await _assignmentService.UpdateStatusAsync(id, userId, dto.Status);
            if (assignment == null)
                return NotFound(new { message = "Assignment not found" });
            return Ok(assignment);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
