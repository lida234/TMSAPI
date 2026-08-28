using Microsoft.EntityFrameworkCore;
using TmsApi.Application.Interfaces;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Domain.Entities;

namespace TmsApi.Infrastructure.Services;

public class StudentService : IStudentService
{
    private readonly TmsDbContext db;

    public StudentService(TmsDbContext db)
    {
        this.db = db;
    }

    
    public async Task<Student> CreateAsync(
        Student student,
        CancellationToken ct)
    {
        db.Students.Add(student);


        // Set shadow property value
        db.Entry(student)
          .Property("LastUpdated")
          .CurrentValue = DateTime.UtcNow;


        await db.SaveChangesAsync(ct);

        return student;
    }

    public async Task<IEnumerable<Student>> GetAllAsync(CancellationToken ct)
{
    return await db.Students
        .AsNoTracking()
        .ToListAsync(ct);
}

public async Task<Student?> GetByIdAsync(int id, CancellationToken ct)
{
    return await db.Students
        .AsNoTracking()
        .FirstOrDefaultAsync(s => s.Id == id, ct);
}

public async Task<Student?> UpdateAsync(Student student, CancellationToken ct)
{
    var existing = await db.Students
        .FirstOrDefaultAsync(s => s.Id == student.Id, ct);

    if (existing == null)
    {
        return null;
    }

    existing.Name = student.Name;
    existing.RegistrationNumber = student.RegistrationNumber;
    existing.GPA = student.GPA;
    existing.IsActive = student.IsActive;

    db.Entry(existing)
        .Property("LastUpdated")
        .CurrentValue = DateTime.UtcNow;

    await db.SaveChangesAsync(ct);

    return existing;
}

public async Task<bool> DeleteAsync(int id, CancellationToken ct)
{
    var student = await db.Students
        .FirstOrDefaultAsync(s => s.Id == id, ct);

    if (student == null)
    {
        return false;
    }

    db.Students.Remove(student);

    await db.SaveChangesAsync(ct);

    return true;
}
}