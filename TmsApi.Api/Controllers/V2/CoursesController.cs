using Asp.Versioning;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Authorization;

using TmsApi.Application.Courses.Queries;
using TmsApi.Application.Dtos;
using TmsApi.Application.Interfaces;
using TmsApi.Infrastructure.Persistence;

namespace TmsApi.Api.Controllers.V2;

//[Authorize(Roles = "Instructor,Admin")]
[ApiController]
[Route("api/v{version:apiVersion}/courses")]
[ApiVersion("2.0")]
[Tags("Courses")]
[Produces("application/json")]
[ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status500InternalServerError)]
public class CoursesController(
    ICourseService courseService,
    LinkGenerator linkGenerator,
    IMediator mediator,
    TmsDbContext dbContext,
    IAuthorizationService authorizationService)
    : ControllerBase
{
    [HttpGet("{id:int}", Name = nameof(GetCourseByIdV2))]
    [ProducesResponseType(
        typeof(CourseDetailDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [EndpointSummary("Get a course by Id")]
    [EndpointDescription(
        "Returns course details with HATEOAS links. " +
        "Returns 404 if the course does not exist.")]
    public async Task<IActionResult> GetCourseByIdV2(
        int id,
        CancellationToken ct)
    {
        var course =
            await courseService.GetByIdAsync(id, ct);

        if (course is null)
        {
            return NotFound();
        }

        var selfHref = linkGenerator.GetPathByName(
            HttpContext,
            nameof(GetCourseByIdV2),
            new { id });

        var enrollmentsHref = linkGenerator.GetPathByAction(
            HttpContext,
            action: "GetEnrollments",
            controller: "Enrollments",
            values: new { courseId = id });

        var links = new List<LinkDto>
        {
            new LinkDto(
                "self",
                selfHref!,
                "GET"),

            new LinkDto(
                "update",
                selfHref!,
                "PUT"),

            new LinkDto(
                "delete",
                selfHref!,
                "DELETE"),

            new LinkDto(
                "enrollments",
                enrollmentsHref
                    ?? $"/api/v2/courses/{id}/enrollments",
                "GET")
        };

        if (course.EnrollmentCount < course.MaxCapacity)
        {
            links.Add(
                new LinkDto(
                    "enroll",
                    enrollmentsHref
                        ?? $"/api/v2/courses/{id}/enrollments",
                    "POST"));
        }

        var detailDto = new CourseDetailDto
        {
            Id = course.Id,
            Code = course.Code,
            Title = course.Title,
            MaxCapacity = course.MaxCapacity,
            EnrollmentCount = course.EnrollmentCount,
            Links = links
        };

        return Ok(detailDto);
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(PagedResponse<CourseResponseDto>),
        StatusCodes.Status200OK)]
    [EndpointSummary("List courses with pagination")]
    [EndpointDescription(
        "Returns a paginated, optionally filtered list of courses. " +
        "pageSize is capped at 50.")]
    public async Task<IActionResult> GetCourses(
        [FromQuery] PagedRequest request,
        CancellationToken ct)
    {
        var result =
            await courseService.GetCoursesAsync(
                request,
                ct);

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(
        typeof(CourseResponseDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    [EndpointSummary("Create a new course")]
    [EndpointDescription(
        "Creates a course with a unique code. " +
        "Returns 409 if the course code already exists.")]
    public async Task<IActionResult> CreateCourse(
        CreateCourseRequest request,
        CancellationToken ct)
    {
        var exists =
            await courseService.CodeExistsAsync(
                request.Code,
                ct);

        if (exists)
        {
            return Conflict(
                new ProblemDetails
                {
                    Title = "Course code already exists",
                    Detail =
                        $"A course with code '{request.Code}' " +
                        "is already registered.",
                    Status =
                        StatusCodes.Status409Conflict
                });
        }

        var result =
            await courseService.CreateAsync(
                request,
                ct);

        return CreatedAtAction(
            nameof(GetCourseByIdV2),
            new { id = result.Id },
            result);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Instructor")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [EndpointSummary("Update a course")]
    [EndpointDescription(
        "Updates a course's title. Only the owning instructor " +
        "or an admin may edit a course.")]
    public async Task<IActionResult> UpdateCourse(
        int id,
        [FromBody] UpdateCourseDto dto,
        CancellationToken ct)
    {
        var course = await dbContext.Courses.FindAsync(
            new object?[] { id },
            ct);

        if (course is null)
        {
            return NotFound();
        }

        var authResult = await authorizationService.AuthorizeAsync(
            User,
            course,
            "CanEditCourse");

        if (!authResult.Succeeded)
        {
            return Forbid();
        }

        course.Title = dto.Title;
        await dbContext.SaveChangesAsync(ct);

        return NoContent();
    }

    [HttpGet("search")]
    [EnableRateLimiting("search")]
    [ProducesResponseType(
        typeof(IReadOnlyList<CourseResponseDto>),
        StatusCodes.Status200OK)]
    [EndpointSummary("Search courses")]
    [EndpointDescription(
        "Searches courses by title or course code.")]
    public async Task<IActionResult> SearchCourses(
        [FromQuery] string? term,
        CancellationToken ct)
    {
        var results =
            await mediator.Send(
                new SearchCoursesQuery(term),
                ct);

        return Ok(results);
    }
}