using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using TmsApi.Application.Courses.Queries;
using TmsApi.Application.Courses.Commands;

namespace TmsApi.Controllers.V2;

[ApiController]
[Route("api/v{version:apiVersion}/courses")]
[ApiVersion("2.0")]
public class CoursesController(IMediator mediator): ControllerBase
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