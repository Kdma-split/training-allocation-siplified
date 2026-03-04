using Microsoft.EntityFrameworkCore;
using traiing_alloc_backend.Data;
using traiing_alloc_backend.Models;

namespace traiing_alloc_backend.Repositories;

public class UserRepository : IUserRepository
{
    private readonly ApplicationDbContext _context;

    public UserRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<User?> GetByIdAsync(int id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<IEnumerable<User>> GetAllEmployeesAsync()
    {
        return await _context.Users
            .Where(u => u.Role == UserRole.Employee)
            .ToListAsync();
    }

    public async Task<User> CreateAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }
}

public class CourseRepository : ICourseRepository
{
    private readonly ApplicationDbContext _context;

    public CourseRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Course>> GetAllAsync()
    {
        return await _context.Courses.ToListAsync();
    }

    public async Task<Course?> GetByIdAsync(int id)
    {
        return await _context.Courses.FindAsync(id);
    }

    public async Task<Course> CreateAsync(Course course)
    {
        _context.Courses.Add(course);
        await _context.SaveChangesAsync();
        return course;
    }

    public async Task<Course> UpdateAsync(Course course)
    {
        _context.Courses.Update(course);
        await _context.SaveChangesAsync();
        return course;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var course = await _context.Courses.FindAsync(id);
        if (course == null) return false;

        _context.Courses.Remove(course);
        await _context.SaveChangesAsync();
        return true;
    }
}

public class CourseAssignmentRepository : ICourseAssignmentRepository
{
    private readonly ApplicationDbContext _context;

    public CourseAssignmentRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<CourseAssignment>> GetAllAsync()
    {
        return await _context.CourseAssignments
            .Include(a => a.User)
            .Include(a => a.Course)
            .ToListAsync();
    }

    public async Task<IEnumerable<CourseAssignment>> GetByUserIdAsync(int userId)
    {
        return await _context.CourseAssignments
            .Include(a => a.Course)
            .Where(a => a.UserId == userId)
            .ToListAsync();
    }

    public async Task<IEnumerable<CourseAssignment>> GetByCourseIdAsync(int courseId)
    {
        return await _context.CourseAssignments
            .Include(a => a.User)
            .Where(a => a.CourseId == courseId)
            .ToListAsync();
    }

    public async Task<CourseAssignment?> GetByIdAsync(int id)
    {
        return await _context.CourseAssignments
            .Include(a => a.User)
            .Include(a => a.Course)
            .FirstOrDefaultAsync(a => a.Id == id);
    }

    public async Task<CourseAssignment?> GetByUserAndCourseAsync(int userId, int courseId)
    {
        return await _context.CourseAssignments
            .FirstOrDefaultAsync(a => a.UserId == userId && a.CourseId == courseId);
    }

    public async Task<CourseAssignment> CreateAsync(CourseAssignment assignment)
    {
        _context.CourseAssignments.Add(assignment);
        await _context.SaveChangesAsync();
        return assignment;
    }

    public async Task<CourseAssignment> UpdateAsync(CourseAssignment assignment)
    {
        _context.CourseAssignments.Update(assignment);
        await _context.SaveChangesAsync();
        return assignment;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var assignment = await _context.CourseAssignments.FindAsync(id);
        if (assignment == null) return false;

        _context.CourseAssignments.Remove(assignment);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteByCourseIdAsync(int courseId)
    {
        var assignments = await _context.CourseAssignments
            .Where(a => a.CourseId == courseId)
            .ToListAsync();
        
        if (assignments.Count == 0) return false;

        _context.CourseAssignments.RemoveRange(assignments);
        await _context.SaveChangesAsync();
        return true;
    }
}
