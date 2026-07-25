using MediatR;
using TmsApi.Application.Dtos;
using TmsApi.Application.Interfaces;

namespace TmsApi.Application.Courses.Queries;

public class GetCoursesHandler(
    ICachedCourseService cachedCourseService)
    : IRequestHandler<GetCoursesQuery, List<CourseResponseDto>>
{
    public async Task<List<CourseResponseDto>> Handle(
        GetCoursesQuery query,
        CancellationToken ct)
    {
        return await cachedCourseService.GetAllCoursesAsync(ct);
    }
}