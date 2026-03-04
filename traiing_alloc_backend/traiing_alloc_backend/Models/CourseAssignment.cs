namespace traiing_alloc_backend.Models;

public enum CourseStatus
{
    NotStarted,
    InProgress,
    Completed
}

public class CourseAssignment
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int CourseId { get; set; }
    public CourseStatus Status { get; set; } = CourseStatus.NotStarted;
    public string path { get; set; } = string.Empty;
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public User User { get; set; } = null!;
    public Course Course { get; set; } = null!;
}
