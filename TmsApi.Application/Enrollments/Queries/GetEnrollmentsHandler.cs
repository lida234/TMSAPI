using MediatR;
using TmsApi.Application.Interfaces;
using TmsApi.Application.Dtos;

namespace TmsApi.Application.Enrollments.Queries;

public class GetEnrollmentsHandler(
    IEnrollmentService enrollmentService)
    : IRequestHandler<GetEnrollmentsQuery, List<EnrollmentResponseDto>>
{
    public async Task<List<EnrollmentResponseDto>> Handle(
        GetEnrollmentsQuery request,
        CancellationToken ct)
    {
        return await enrollmentService.GetAllAsync(ct);
    }
}