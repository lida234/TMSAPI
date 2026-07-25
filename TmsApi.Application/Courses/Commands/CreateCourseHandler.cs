using MediatR;
using TmsApi.Application.Dtos;
using TmsApi.Application.Interfaces;

namespace TmsApi.Application.Courses.Commands;

public class CreateCourseHandler(
    ICourseService courseService,
    ICachedCourseService cachedCourseService)
    : IRequestHandler<CreateCourseCommand, CourseResponseDto>
{
    public async Task<CourseResponseDto> Handle(
        CreateCourseCommand command,
        CancellationToken ct)
    {
        var course = await courseService.CreateAsync(
            command.Request,
            ct);

        await cachedCourseService
            .InvalidateCourseCacheAsync(ct);

        return course;
    }
}