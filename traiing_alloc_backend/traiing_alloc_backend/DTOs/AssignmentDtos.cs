namespace traiing_alloc_backend.DTOs;

public class CreateAssignmentDto
{
    public int EmployeeId { get; set; }
    public int CourseId { get; set; }
}

public class CreateAssignmentByEmailDto
{
    public string Email { get; set; } = string.Empty;
    public int CourseId { get; set; }
}

public class CreateAssignmentByUserIdDto
{
    public int CourseId { get; set; }
}

public class CreateAssignmentsBulkByEmailDto
{
    public string Email { get; set; } = string.Empty;
    public IEnumerable<int> CourseIds { get; set; } = Enumerable.Empty<int>();
}

public class CreateAssignmentsBulkByUserIdDto
{
    public IEnumerable<int> CourseIds { get; set; } = Enumerable.Empty<int>();
}

public class UpdateAssignmentDto
{
    public int EmployeeId { get; set; }
    public int CourseId { get; set; }
}

public class UpdateStatusDto
{
    public string Status { get; set; } = string.Empty;
}

public class AssignmentDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string EmployeeEmail { get; set; } = string.Empty;
    public int CourseId { get; set; }
    public string CourseTitle { get; set; } = string.Empty;
    public string? CourseFilePath { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
