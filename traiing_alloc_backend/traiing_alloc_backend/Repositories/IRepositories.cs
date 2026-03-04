using traiing_alloc_backend.Models;

namespace traiing_alloc_backend.Repositories;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);
    Task<User?> GetByIdAsync(int id);
    Task<IEnumerable<User>> GetAllEmployeesAsync();
    Task<User> CreateAsync(User user);
}

public interface ICourseRepository
{
    Task<IEnumerable<Course>> GetAllAsync();
    Task<Course?> GetByIdAsync(int id);
    Task<Course> CreateAsync(Course course);
    Task<Course> UpdateAsync(Course course);
    Task<bool> DeleteAsync(int id);
}

public interface ICourseAssignmentRepository
{
    Task<IEnumerable<CourseAssignment>> GetAllAsync();
    Task<IEnumerable<CourseAssignment>> GetByUserIdAsync(int userId);
    Task<IEnumerable<CourseAssignment>> GetByCourseIdAsync(int courseId);
    Task<CourseAssignment?> GetByIdAsync(int id);
    Task<CourseAssignment?> GetByUserAndCourseAsync(int userId, int courseId);
    Task<CourseAssignment> CreateAsync(CourseAssignment assignment);
    Task<CourseAssignment> UpdateAsync(CourseAssignment assignment);
    Task<bool> DeleteAsync(int id);
    Task<bool> DeleteByCourseIdAsync(int courseId);
}
