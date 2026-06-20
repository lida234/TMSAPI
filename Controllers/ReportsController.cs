using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Data;

namespace TmsApi.Controllers;

[ApiController]
[Route("api/reports")]
public class ReportsController : ControllerBase
{
    private readonly TmsDbContext context;

    public ReportsController(TmsDbContext context)
    {
        this.context = context;
    }

    [HttpGet("registrar-report")]
public async Task<IActionResult> GetRegistrarReport()
{
    // Query 1
    var activeHighGpaCount = await context.Students
        .Where(s => s.IsActive && s.GPA >= 3.0m)
        .CountAsync();

    // Query 2
    var courseEnrollmentCounts = await context.Courses
        .Select(c => new
        {
            c.Title,
            EnrollmentCount = c.Enrollments.Count()
        })
        .OrderByDescending(x => x.EnrollmentCount)
        .ToListAsync();

    // Query 3
    var courseAverageGpas = await context.Enrollments
        .GroupBy(e => e.Course.Title)
        .Select(g => new
        {
            Course = g.Key,
            AverageGPA = g.Average(e => e.Student.GPA)
        })
        .ToListAsync();

    // Query 4
    var studentsWithoutEnrollments = await context.Students
        .Where(s => !s.Enrollments.Any())
        .Select(s => s.Name)
        .ToListAsync();

    return Ok(new
    {
        activeHighGpaCount,
        courseEnrollmentCounts,
        courseAverageGpas,
        studentsWithoutEnrollments
    });
}
}