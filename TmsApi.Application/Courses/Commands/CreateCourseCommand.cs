using MediatR;
using TmsApi.Application.Dtos;

namespace TmsApi.Application.Courses.Commands;

public record CreateCourseCommand(
    CreateCourseRequest Request)
    : IRequest<CourseResponseDto>;