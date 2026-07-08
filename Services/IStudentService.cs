using TmsApi.Entities;

namespace TmsApi.Services;

public interface IStudentService
{
    Task<IEnumerable<Student>> GetAllAsync(CancellationToken ct);
    
    Task<Student?> GetByIdAsync(int id, CancellationToken ct);

    Task<Student> CreateAsync(Student student, CancellationToken ct);

    Task<Student?> UpdateAsync(Student student, CancellationToken ct);

    Task<bool> DeleteAsync(int id, CancellationToken ct);
}