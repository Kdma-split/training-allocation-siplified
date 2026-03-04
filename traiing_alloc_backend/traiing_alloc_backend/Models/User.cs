namespace traiing_alloc_backend.Models;

public enum UserRole
{
    Employee,
    Admin
}

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Employee;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<CourseAssignment> CourseAssignments { get; set; } = new List<CourseAssignment>();
}
