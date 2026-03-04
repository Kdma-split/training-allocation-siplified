using traiing_alloc_backend.DTOs;
using traiing_alloc_backend.Models;
using traiing_alloc_backend.Repositories;

namespace traiing_alloc_backend.Services;

public interface ICourseService
{
    Task<IEnumerable<CourseDto>> GetAllCoursesAsync();
    Task<CourseDto?> GetCourseByIdAsync(int id);
    Task<CourseDto> CreateCourseAsync(CreateCourseDto dto);
    Task<CourseDto?> UpdateCourseAsync(int id, UpdateCourseDto dto);
    Task<bool> DeleteCourseAsync(int id);
}

public class CourseService : ICourseService
{
    private readonly ICourseRepository _courseRepository;
    private readonly ICourseAssignmentRepository _assignmentRepository;
    private readonly IWebHostEnvironment _environment;

    private const string CoursesFolder = "storage";

    public CourseService(ICourseRepository courseRepository, ICourseAssignmentRepository assignmentRepository, IWebHostEnvironment environment)
    {
        _courseRepository = courseRepository;
        _assignmentRepository = assignmentRepository;
        _environment = environment;
    }

    public async Task<IEnumerable<CourseDto>> GetAllCoursesAsync()
    {
        var courses = await _courseRepository.GetAllAsync();
        return courses.Select(MapToDto);
    }

    public async Task<CourseDto?> GetCourseByIdAsync(int id)
    {
        var course = await _courseRepository.GetByIdAsync(id);
        return course == null ? null : MapToDto(course);
    }

    public async Task<CourseDto> CreateCourseAsync(CreateCourseDto dto)
    {
        string? filePath = null;

        if (dto.File != null && dto.File.Length > 0)
        {
            filePath = await SaveFileAsync(dto.File);
        }

        var course = new Course
        {
            Title = dto.Title,
            Description = dto.Description,
            Instructor = dto.Instructor,
            DurationHours = dto.DurationHours,
            FilePath = filePath
        };

        var created = await _courseRepository.CreateAsync(course);
        return MapToDto(created);
    }

    public async Task<CourseDto?> UpdateCourseAsync(int id, UpdateCourseDto dto)
    {
        var course = await _courseRepository.GetByIdAsync(id);
        if (course == null) return null;

        if (dto.File != null && dto.File.Length > 0)
        {
            if (!string.IsNullOrEmpty(course.FilePath))
            {
                await DeleteFileAsync(course.FilePath);
            }
            course.FilePath = await SaveFileAsync(dto.File);
        }

        course.Title = dto.Title;
        course.Description = dto.Description;
        course.Instructor = dto.Instructor;
        course.DurationHours = dto.DurationHours;
        course.UpdatedAt = DateTime.UtcNow;

        var updated = await _courseRepository.UpdateAsync(course);
        return MapToDto(updated);
    }

    public async Task<bool> DeleteCourseAsync(int id)
    {
        var course = await _courseRepository.GetByIdAsync(id);
        if (course == null) return false;

        if (!string.IsNullOrEmpty(course.FilePath))
        {
            await DeleteFileAsync(course.FilePath);
        }

        await _assignmentRepository.DeleteByCourseIdAsync(id);

        return await _courseRepository.DeleteAsync(id);
    }

    private async Task<string> SaveFileAsync(IFormFile file)
    {
        var uploadsFolder = Path.Combine(_environment.WebRootPath ?? _environment.ContentRootPath, CoursesFolder);
        
        if (!Directory.Exists(uploadsFolder))
        {
            Directory.CreateDirectory(uploadsFolder);
        }

        var uniqueFileName = $"{Guid.NewGuid()}_{file.FileName}";
        var filePath = Path.Combine(uploadsFolder, uniqueFileName);

        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return Path.Combine(CoursesFolder, uniqueFileName);
    }

    private Task DeleteFileAsync(string filePath)
    {
        var fullPath = Path.Combine(_environment.WebRootPath ?? _environment.ContentRootPath, filePath);
        
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
        }

        return Task.CompletedTask;
    }

    private static CourseDto MapToDto(Course course)
    {
        return new CourseDto
        {
            Id = course.Id,
            Title = course.Title,
            Description = course.Description,
            Instructor = course.Instructor,
            DurationHours = course.DurationHours,
            FilePath = course.FilePath,
            CreatedAt = course.CreatedAt,
            UpdatedAt = course.UpdatedAt
        };
    }
}
