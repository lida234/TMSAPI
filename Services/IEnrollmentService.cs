using TmsApi.Dtos;
using TmsApi.Entities;
namespace TmsApi.Services;

public interface IEnrollmentService
{
    Task<EnrollmentResponseDto?> GetByIdAsync( int courseId, int id, CancellationToken ct);

    Task<EnrollmentResponseDto> CreateAsync(int courseId, EnrollStudentRequest request, CancellationToken ct);

    Task<List<EnrollmentResponseDto>> GetByCourseAsync(int courseId, CancellationToken ct);
    //Task<EnrollStudentRequest> EnrollAsync(int studentId, int courseId);

    //Task<EnrollmentResponseDto?> GetByIdAsync(int id);

    //Task<IReadOnlyList<Enrollment>> GetAllAsync();

    //Task<bool> DeleteAsync(int id);

    //Task ArchiveOldEnrollmentsAsync(DateTime cutoff, CancellationToken ct);
}