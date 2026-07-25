using MediatR;
using TmsApi.Application.Interfaces;

namespace TmsApi.Application.Courses.Commands;

public class UpdateCourseHandler(
    ICourseService courseService,
    ICachedCourseService cachedCourseService)
    : IRequestHandler<UpdateCourseCommand, bool>
{
    public async Task<bool> Handle(
        UpdateCourseCommand command,
        CancellationToken ct)
    {
        var result = await courseService.UpdateAsync(
            command,
            ct);

        if (!result)
        {
            return false;
        }

        await cachedCourseService
            .InvalidateCourseCacheAsync(ct);

        return true;
    }
}