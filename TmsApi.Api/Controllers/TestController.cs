using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Api.Controllers;

[ApiController]
[Route("api/test")]
public class TestController : ControllerBase
{
    private readonly TmsDbContext db;

    public TestController(TmsDbContext db)
    {
        this.db = db;
    }

    [HttpGet("nplusone")]
    public async Task<IActionResult> TestNPlusOne(
        CancellationToken cancellationToken)
    {
        var students = await db.Students
            .AsNoTracking()
            .Include(s => s.Enrollments)
            .ToListAsync(cancellationToken);

        foreach (var s in students)
        {


            Console.WriteLine($"{s.Name}: {s.Enrollments.Count} enrollments");
        }

        return Ok("Check console logs");
    }
}