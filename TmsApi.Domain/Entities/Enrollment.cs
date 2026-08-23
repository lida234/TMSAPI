using System;
using TmsApi.Domain.Enums;

namespace TmsApi.Domain.Entities;




// public enum EnrollmentStatus 
// {
//     Pending,
//     Approved,
//     Rejected
// }

public class Enrollment
{
    // Primary key
    public int Id { get; set; }

    // Foreign key to Student
    public int StudentId { get; set; }

    // Foreign key to Course
    public int CourseId { get; set; }

    // Student's grade in the course
    // Nullable because the course may still be in progress
    public decimal? Grade { get; set; }

    public bool IsArchived { get; set; } = false;

    // Date and time of enrollment
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;

    // Navigation property to Student
    public Student Student { get; set; } = null!;

    // Navigation property to Course
    public Course Course { get; set; } = null!;

    public string Status { get; set; } = EnrollmentStatus.Pending;
}