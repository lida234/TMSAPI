namespace TmsApi.Domain.Entities;

public class Student
{
    // Surrogate primary key
    // Internal database ID used for relationships
    public int Id { get; set; }

    // Natural key
    // Human-readable student identifier
    // Uniqueness will be configured in EF Core
    public required string RegistrationNumber { get; set; }

    // Student's full name
    public required string Name { get; set; }

    // Grade Point Average
    public decimal GPA { get; set; }

    // Indicates whether the student is active
    public bool IsActive { get; set; } = true;

    public bool IsDeleted { get; set; } = false;

    // Navigation property
    // One student can have many enrollments
    public ICollection<Enrollment> Enrollments { get; set; }
        = new List<Enrollment>();
}