using traiing_alloc_backend.DTOs;
using traiing_alloc_backend.Models;
using traiing_alloc_backend.Repositories;

namespace traiing_alloc_backend.Services;

public interface IAssignmentService
{
    Task<IEnumerable<AssignmentDto>> GetAllAssignmentsAsync();
    Task<IEnumerable<AssignmentDto>> GetEmployeeAssignmentsAsync(int employeeId);
    Task<IEnumerable<AssignmentDto>> GetAssignmentsByEmailAsync(string email);
    Task<AssignmentDto?> CreateAssignmentAsync(CreateAssignmentDto dto);
    Task<AssignmentDto?> UpdateAssignmentAsync(int id, UpdateAssignmentDto dto);
    Task<AssignmentDto?> UpdateAssignmentByEmailAsync(string email, int courseId);
    Task<AssignmentDto?> UpdateAssignmentByUserIdAsync(int userId, int courseId);
    Task<IEnumerable<AssignmentDto>> UpdateAssignmentsBulkAsync(string email, IEnumerable<int> courseIds);
    Task<IEnumerable<AssignmentDto>> UpdateAssignmentsBulkByUserIdAsync(int userId, IEnumerable<int> courseIds);
    Task<bool> RemoveAssignmentAsync(int id);
    Task<AssignmentDto?> UpdateStatusAsync(int assignmentId, int userId, string status);
}

public class AssignmentService : IAssignmentService
{
    private readonly ICourseAssignmentRepository _assignmentRepository;
    private readonly ICourseRepository _courseRepository;
    private readonly IUserRepository _userRepository;

    public AssignmentService(
        ICourseAssignmentRepository assignmentRepository,
        ICourseRepository courseRepository,
        IUserRepository userRepository)
    {
        _assignmentRepository = assignmentRepository;
        _courseRepository = courseRepository;
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<AssignmentDto>> GetAllAssignmentsAsync()
    {
        var assignments = await _assignmentRepository.GetAllAsync();
        return assignments.Select(MapToDto);
    }

    public async Task<IEnumerable<AssignmentDto>> GetEmployeeAssignmentsAsync(int employeeId)
    {
        var assignments = await _assignmentRepository.GetByUserIdAsync(employeeId);
        return assignments.Select(MapToDto);
    }

    public async Task<IEnumerable<AssignmentDto>> GetAssignmentsByEmailAsync(string email)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        if (user == null)
            throw new InvalidOperationException("User does not exist");

        var assignments = await _assignmentRepository.GetByUserIdAsync(user.Id);
        return assignments.Select(MapToDto);
    }

    public async Task<AssignmentDto?> UpdateAssignmentByEmailAsync(string email, int courseId)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        if (user == null)
            throw new InvalidOperationException("User does not exist");

        return await UpdateAssignmentByUserIdAsync(user.Id, courseId);
    }

    public async Task<AssignmentDto?> UpdateAssignmentByUserIdAsync(int userId, int courseId)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new InvalidOperationException("User does not exist");

        var course = await _courseRepository.GetByIdAsync(courseId);
        if (course == null)
            throw new InvalidOperationException("Course does not exist");

        var existing = await _assignmentRepository.GetByUserAndCourseAsync(userId, courseId);
        if (existing != null)
            throw new InvalidOperationException("Course already assigned to this employee");

        var assignment = new CourseAssignment
        {
            UserId = userId,
            CourseId = courseId,
            Status = CourseStatus.NotStarted
        };

        var created = await _assignmentRepository.CreateAsync(assignment);
        return MapToDto(created);
    }

    public async Task<IEnumerable<AssignmentDto>> UpdateAssignmentsBulkAsync(string email, IEnumerable<int> courseIds)
    {
        var user = await _userRepository.GetByEmailAsync(email);
        if (user == null)
            throw new InvalidOperationException("User does not exist");

        return await UpdateAssignmentsBulkByUserIdAsync(user.Id, courseIds);
    }

    public async Task<IEnumerable<AssignmentDto>> UpdateAssignmentsBulkByUserIdAsync(int userId, IEnumerable<int> courseIds)
    {
        var user = await _userRepository.GetByIdAsync(userId);
        if (user == null)
            throw new InvalidOperationException("User does not exist");

        var createdAssignments = new List<CourseAssignment>();

        foreach (var courseId in courseIds)
        {
            var course = await _courseRepository.GetByIdAsync(courseId);
            if (course == null)
                throw new InvalidOperationException($"Course with id {courseId} does not exist");

            var existing = await _assignmentRepository.GetByUserAndCourseAsync(userId, courseId);
            if (existing != null)
                continue;

            var assignment = new CourseAssignment
            {
                UserId = userId,
                CourseId = courseId,
                Status = CourseStatus.NotStarted
            };

            var created = await _assignmentRepository.CreateAsync(assignment);
            createdAssignments.Add(created);
        }

        return createdAssignments.Select(MapToDto);
    }

    public async Task<AssignmentDto?> CreateAssignmentAsync(CreateAssignmentDto dto)
    {
        var course = await _courseRepository.GetByIdAsync(dto.CourseId);
        if (course == null)
            throw new InvalidOperationException("Course does not exist");

        var employee = await _userRepository.GetByIdAsync(dto.EmployeeId);
        if (employee == null)
            throw new InvalidOperationException("Employee does not exist");

        var existing = await _assignmentRepository.GetByUserAndCourseAsync(dto.EmployeeId, dto.CourseId);
        if (existing != null)
            throw new InvalidOperationException("Course already assigned to this employee");

        var assignment = new CourseAssignment
        {
            UserId = dto.EmployeeId,
            CourseId = dto.CourseId,
            Status = CourseStatus.NotStarted
        };

        var created = await _assignmentRepository.CreateAsync(assignment);
        return MapToDto(created);
    }

    public async Task<AssignmentDto?> UpdateAssignmentAsync(int id, UpdateAssignmentDto dto)
    {
        var assignment = await _assignmentRepository.GetByIdAsync(id);
        if (assignment == null) return null;

        var user = await _userRepository.GetByIdAsync(dto.EmployeeId);
        if (user == null)
            throw new InvalidOperationException("User does not exist");

        var course = await _courseRepository.GetByIdAsync(dto.CourseId);
        if (course == null)
            throw new InvalidOperationException("Course does not exist");

        var existing = await _assignmentRepository.GetByUserAndCourseAsync(dto.EmployeeId, dto.CourseId);
        if (existing != null && existing.Id != id)
            throw new InvalidOperationException("Course already assigned to this employee");

        assignment.UserId = dto.EmployeeId;
        assignment.CourseId = dto.CourseId;
        assignment.UpdatedAt = DateTime.UtcNow;

        var updated = await _assignmentRepository.UpdateAsync(assignment);
        return MapToDto(updated);
    }

    public async Task<bool> RemoveAssignmentAsync(int id)
    {
        return await _assignmentRepository.DeleteAsync(id);
    }

    public async Task<AssignmentDto?> UpdateStatusAsync(int assignmentId, int userId, string status)
    {
        var assignment = await _assignmentRepository.GetByIdAsync(assignmentId);
        if (assignment == null) return null;

        if (assignment.UserId != userId)
            throw new InvalidOperationException("Cannot update status of course not assigned to you");

        if (!Enum.TryParse<CourseStatus>(status, true, out var newStatus))
            throw new InvalidOperationException("Invalid status");

        assignment.Status = newStatus;
        assignment.UpdatedAt = DateTime.UtcNow;

        var updated = await _assignmentRepository.UpdateAsync(assignment);
        return MapToDto(updated);
    }

    private static AssignmentDto MapToDto(CourseAssignment assignment)
    {
        return new AssignmentDto
        {
            Id = assignment.Id,
            EmployeeId = assignment.UserId,
            EmployeeName = assignment.User?.Name ?? string.Empty,
            EmployeeEmail = assignment.User?.Email ?? string.Empty,
            CourseId = assignment.CourseId,
            CourseTitle = assignment.Course?.Title ?? string.Empty,
            CourseFilePath = assignment.Course?.FilePath,
            Status = assignment.Status.ToString(),
            AssignedAt = assignment.AssignedAt,
            UpdatedAt = assignment.UpdatedAt
        };
    }
}
