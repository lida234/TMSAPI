using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TmsApi.Application.Courses.Queries;
using TmsApi.Application.Courses.Commands;
using Microsoft.AspNetCore.RateLimiting;

namespace TmsApi.Controllers.V2;

[ApiController]
[Route("api/v{version:apiVersion}/courses")]
[ApiVersion("2.0")]
public class CoursesController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCourses(
        CancellationToken ct)
    {
        var result = await mediator.Send(
            new GetCoursesQuery(),
            ct);

        return Ok(result);
    }

    [HttpGet("search")]
    [EnableRateLimiting("search")]
    public async Task<IActionResult> SearchCourses(
[FromQuery] string? term, CancellationToken ct)
    {
        var results = await mediator.Send(new SearchCoursesQuery(term), ct);
        return Ok(results);
    }

    //     [HttpPost]
    // public async Task<IActionResult> CreateCourse(
    //     CreateCourseRequest request,
    //     CancellationToken ct)
    // {
    //     var course = await mediator.Send(
    //         new CreateCourseCommand(request),
    //         ct);

    //     return CreatedAtAction(
    //         nameof(GetCourses),
    //         new { id = course.Id },
    //         course);
    // }
}