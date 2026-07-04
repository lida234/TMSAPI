using Tms.Api.Entites;
namespace Tms.Api.Services;
public interface ICourseService{
    Task<Course?> GetByIdAsync(int id, CancellationToken ct);
    Task<Course> CreateAsynce(Course course, CancilationToken ct);
}