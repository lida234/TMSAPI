using MediatR;
using TmsApi.Application.Dtos;
using TmsApi.Application.Interfaces;

namespace TmsApi.Application.Courses.Queries;

public class SearchCoursesHandler(
    ICourseService courseService)
    : IRequestHandler<
        SearchCoursesQuery,
        IReadOnlyList<CourseResponseDto>>
{
    public Task<IReadOnlyList<CourseResponseDto>> Handle(
        SearchCoursesQuery query,
        CancellationToken ct)
    {
        return courseService.SearchAsync(
            query.Term,
            ct);
    }
}