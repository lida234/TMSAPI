using Microsoft.EntityFrameworkCore;
using TmsApi.Application.Interfaces;
using Microsoft.Extensions.Logging;
using TmsApi.Application.Dtos;
using TmsApi.Infrastructure.Persistence;
using TmsApi.Domain.Entities;
using TmsApi.Application.Courses.Commands;

namespace TmsApi.Infrastructure.Services;

public class CourseService(
    TmsDbContext context,
    ILogger<CourseService> logger) : ICourseService
{
    public Task<CourseResponseDto?> GetByIdAsync(
        int id,
        CancellationToken ct)
    {
        return context.Courses
            .AsNoTracking()
            .Where(c => c.Id == id)
            .Select(c => new CourseResponseDto(
                c.Id,
                c.Code,
                c.Title,
                c.MaxCapacity,
                c.Enrollments.Count))
            .FirstOrDefaultAsync(ct);
    }


    public async Task<Course?> GetByCodeAsync(
    string code,
    CancellationToken ct)
    {
        return await context.Courses
            .Include(c => c.Enrollments)
            .FirstOrDefaultAsync(
                c => c.Code == code, ct
            );
    }




    public async Task<CourseResponseDto> CreateAsync(
        CreateCourseRequest request,
        CancellationToken ct)
    {
        var course = new Course
        {
            Code = request.Code,
            Title = request.Title,
            MaxCapacity = request.MaxCapacity
        };

        context.Courses.Add(course);

        await context.SaveChangesAsync(ct);

        logger.LogInformation(
            "Created course {CourseId} ({Code})",
            course.Id,
            course.Code);

        return (await GetByIdAsync(course.Id, ct))!;
    }

    public Task<bool> CodeExistsAsync(string code, CancellationToken ct) =>
        context.Courses.AsNoTracking().AnyAsync(c => c.Code == code, ct);


    public async Task<List<CourseResponseDto>> GetAllAsync(
    CancellationToken ct)
    {
        return await context.Courses
            .AsNoTracking()
            .Select(c => new CourseResponseDto(
                c.Id,
                c.Code,
                c.Title,
                c.MaxCapacity,
                c.Enrollments.Count))
            .ToListAsync(ct);
    }

    public async Task<PagedResponse<CourseResponseDto>> GetCoursesAsync(
    PagedRequest request,
    CancellationToken ct)
    {
        // 1. Start with a no-tracking query
        IQueryable<Course> query = context.Courses.AsNoTracking();

        // 2. Apply search if provided
        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            query = query.Where(c =>
            EF.Functions.ILike(c.Title, $"%{request.Search}%") ||
           EF.Functions.ILike(c.Code, $"%{request.Search}%"));
        }

        // 3. Count before paging
        var totalCount = await query.CountAsync(ct);

        // 4. Apply sorting
        IQueryable<Course> sortedQuery = request.OrderBy switch
        {
            "Code" => request.Descending
            ? query.OrderByDescending(c => c.Code)
            : query.OrderBy(c => c.Code),

            "MaxCapacity" => request.Descending
            ? query.OrderByDescending(c => c.MaxCapacity)
            : query.OrderBy(c => c.MaxCapacity),

            _ => request.Descending
           ? query.OrderByDescending(c => c.Title)
           : query.OrderBy(c => c.Title)
        };

        // 5. Apply paging and projection
        var items = await sortedQuery
        .Skip((request.Page - 1) * request.PageSize)
        .Take(request.PageSize)
        .Select(c => new CourseResponseDto(
            c.Id,
            c.Code,
            c.Title,
            c.MaxCapacity,
            c.Enrollments.Count))
        .ToListAsync(ct);

        // 6. Return the paged response
        return new PagedResponse<CourseResponseDto>
        {
            Items = items,
            TotalCount = totalCount,
            Page = request.Page,
            PageSize = request.PageSize
        };
    }

    public async Task<bool> UpdateAsync(
    UpdateCourseCommand command,
    CancellationToken ct)
    {
        var course = await context.Courses
            .FirstOrDefaultAsync(
                c => c.Id == command.Id,
                ct);

        if (course is null)
        {
            return false;
        }

        course.Code = command.Code;
        course.Title = command.Title;
        course.MaxCapacity = command.MaxCapacity;

        await context.SaveChangesAsync(ct);

        return true;
    }

    public async Task<bool> DeleteAsync(
        int id,
        CancellationToken ct)
    {
        var course = await context.Courses
            .FirstOrDefaultAsync(
                c => c.Id == id,
                ct);

        if (course is null)
        {
            return false;
        }

        context.Courses.Remove(course);

        await context.SaveChangesAsync(ct);

        return true;
    }

    public async Task<IReadOnlyList<CourseResponseDto>> SearchAsync(
        string? term,
        CancellationToken ct)
    {
        var query = context.Courses
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(term))
        {
            query = query.Where(c =>
                EF.Functions.ILike(c.Title, $"%{term}%") ||
                EF.Functions.ILike(c.Code, $"%{term}%"));
        }

        return await query
            .OrderBy(c => c.Title)
            .Select(c => new CourseResponseDto(
                c.Id,
                c.Code,
                c.Title,
                c.MaxCapacity,
                c.Enrollments.Count))
            .ToListAsync(ct);
    }
}