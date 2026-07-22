namespace TmsApi.Domain.Entities;

public class Assessment
{
    // Primary key
    public int Id { get; set; }

    // Assessment name (e.g., Midterm, Final Exam, Assignment 1)
    public required string Title { get; set; }

    // Maximum score a student can earn
    public decimal MaxScore { get; set; }

    // Contribution to the final grade
    // Example: 0.30m = 30%
    public decimal Weight { get; set; }

    // Foreign key to the Course table
    public int CourseId { get; set; }

    // Navigation property to the related Course
    public Course Course { get; set; } = null!;
}