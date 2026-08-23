using TmsApi.Application.Dtos;
using TmsApi.Domain.Entities;
namespace TmsApi.Application.Interfaces;
public interface IEnrollmentService
{
    Task<EnrollmentResponseDto?> GetByIdAsync( int courseId, int id, CancellationToken ct);

    Task<EnrollmentResponseDto> CreateAsync(int courseId, EnrollStudentRequest request, CancellationToken ct);

    Task<List<EnrollmentResponseDto>> GetByCourseAsync(int courseId, CancellationToken ct);

    Task<bool> ExistsAsync(int studentId,string courseCode,CancellationToken ct);


    Task AddAsync(Enrollment enrollment,CancellationToken ct);


    Task<List<EnrollmentResponseDto>> GetAllAsync(CancellationToken ct);

    Task<List<Enrollment>> GetByStudentIdAsync(int studentId,CancellationToken ct);

    Task<bool> ApproveAsync(int enrollmentId, CancellationToken ct);
    //Task<EnrollStudentRequest> EnrollAsync(int studentId, int courseId);

    //Task<EnrollmentResponseDto?> GetByIdAsync(int id);

    //Task<IReadOnlyList<Enrollment>> GetAllAsync();

    //Task<bool> DeleteAsync(int id);

    //Task ArchiveOldEnrollmentsAsync(DateTime cutoff, CancellationToken ct);
}