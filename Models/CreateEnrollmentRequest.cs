namespace TmsApi.Models;
public record CreateEnrollmentRequest(
    int StudentId,
    int CourseId
);