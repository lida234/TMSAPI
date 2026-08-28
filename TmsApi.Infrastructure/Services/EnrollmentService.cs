using Microsoft.EntityFrameworkCore;
using TmsApi.Application.Interfaces;
using Microsoft.Extensions.Logging;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Domain.Entities;
using TmsApi.Application.Dtos;
using TmsApi.Domain.Enums;

namespace TmsApi.Infrastructure.Services;

public class EnrollmentService(
    TmsDbContext context,
    ILogger<EnrollmentService> logger)
    : IEnrollmentService
{
    public Task<List<EnrollmentResponseDto>> GetByCourseAsync(int courseId, CancellationToken ct)
    => context.Enrollments
        .AsNoTracking()
        .Where(e => e.CourseId == courseId)
            .Select(e => new EnrollmentResponseDto(
                e.Id,
                e.CourseId,
                e.Course.Title,
                e.StudentId,
                e.Student.Name,
                e.Status,

                e.EnrolledAt
))
            .ToListAsync(ct);
    public Task<EnrollmentResponseDto?> GetByIdAsync(
        int courseId,
        int id,
        CancellationToken ct) =>
        context.Enrollments
            .AsNoTracking()
            .Where(e => e.Id == id && e.CourseId == courseId)
            .Select(e => new EnrollmentResponseDto(
                e.Id,
                e.CourseId,
                e.Course.Title,
                e.StudentId,
                e.Student.Name,
                e.Status,

                e.EnrolledAt
))
            .FirstOrDefaultAsync(ct);

    public async Task<EnrollmentResponseDto> CreateAsync(
        int courseId,
        EnrollStudentRequest request,
        CancellationToken ct)
    {
        var enrollment = new Enrollment
        {
            CourseId = courseId,
            StudentId = request.StudentId,
            EnrolledAt = DateTime.UtcNow
        };

        context.Enrollments.Add(enrollment);

        await context.SaveChangesAsync(ct);

        logger.LogInformation(
            "Student {StudentId} enrolled in course {CourseId}",
            enrollment.StudentId,
            enrollment.CourseId);

        var result = await GetByIdAsync(
            courseId,
            enrollment.Id,
            ct);

        return result!;
    }

    public async Task<bool> ExistsAsync(
        int studentId,
        string courseCode,
        CancellationToken ct)
    {
        return await context.Enrollments
            .AnyAsync(
                e =>
                e.StudentId == studentId &&
                e.Course.Code == courseCode,
                ct);
    }

    public async Task AddAsync(
        Enrollment enrollment,
        CancellationToken ct)
    {
        context.Enrollments.Add(enrollment);

        await context.SaveChangesAsync(ct);
    }


    public async Task<List<EnrollmentResponseDto>> GetAllAsync(
    CancellationToken ct)
    {
        return await context.Enrollments
            .AsNoTracking()
            .Select(e => new EnrollmentResponseDto(
                e.Id,
                e.CourseId,
                e.Course.Title,
                e.StudentId,
                e.Student.Name,
                e.Status,

                e.EnrolledAt
    ))
            .ToListAsync(ct);
    }


    public async Task<List<Enrollment>> GetByStudentIdAsync(
        int studentId,
        CancellationToken ct)
    {
        return await context.Enrollments
            .Include(e => e.Course)
            .Where(e => e.StudentId == studentId)
            .ToListAsync(ct);
    }

    public async Task<bool> ApproveAsync(
    int id,
    CancellationToken ct)
{
    var enrollment = await context.Enrollments
        .FirstOrDefaultAsync(e => e.Id == id, ct);

    if (enrollment is null)
    {
        return false;
    }

    enrollment.Status = EnrollmentStatus.Approved;

    await context.SaveChangesAsync(ct);

    return true;
}

}
public class TmsDatabaseException(string message) : Exception(message);