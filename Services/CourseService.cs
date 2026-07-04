using Microsoft.EntityFrameworkCore;
using Tms.Api.Data;
using Tms.Api.Entities;
namespace Tms.Api.Services;
public class CourseService(TmsDbContext context, ILogger<CourseService>logger):IcourseService
{
    public async Task<Course?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await context.Courses
        .AsNoTracking()
        .FirstOrDefaultAsync(c => c.Id == id, ct);
    }

    public async Task<Course> CreateAsynce(Course course, CancellationToken ct)
    {
        context.Courses.Add(course);
        await context.SaveChangesAsync(ct);
        logger.LogInformation("Created course with Id {Id}", course.Id);
        return course;
    }
}