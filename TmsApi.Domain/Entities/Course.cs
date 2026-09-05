namespace TmsApi.Domain.Entities;

public class Course
{
    // Surrogate primary key
    // Internal database ID used for relationships
    public int Id { get; set; }

    // Natural key
    // Human-readable course code
    // Uniqueness will be configured in EF Core
    public required string Code { get; set; }

    // Course title
    public required string Title { get; set; }

    // Maximum number of students allowed
    public int MaxCapacity { get; set; }

    public string? InstructorId { get; set; }


    // Navigation property
    // One course can have many enrollments
    public ICollection<Enrollment> Enrollments { get; set; }
        = new List<Enrollment>();
}