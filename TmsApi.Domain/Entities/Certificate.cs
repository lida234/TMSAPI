using System;

namespace TmsApi.Domain.Entities;

public class Certificate
{
    // Surrogate primary key
    // Internal database ID
    public int Id { get; set; }

    // Natural key
    // Human-readable certificate number
    // Uniqueness will be configured in EF Core
    public required string SerialNumber { get; set; }

    // Date and time the certificate was issued
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;

    // Foreign key to Student
    public int StudentId { get; set; }

    // Foreign key to Course
    public int CourseId { get; set; }

    // Navigation property to Student
    public Student Student { get; set; } = null!;

    // Navigation property to Course
    public Course Course { get; set; } = null!;
}