using Microsoft.AspNetCore.Mvc;
using TmsApi.Domain.Entities;
using TmsApi.Application.Dtos;
using TmsApi.Infrastructure.Services;
using TmsApi.Application.Interfaces;
using Asp.Versioning;


namespace TmsApi.Api.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/students")]
[ApiVersion("2.0")]
public class StudentsController(IStudentService studentService) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetStudents(CancellationToken ct)
    {
        var students = await studentService.GetAllAsync(ct);
        return Ok(students);
    }

    [HttpGet("{id:int}", Name = nameof(GetStudentById))]
    public async Task<IActionResult> GetStudentById(int id, CancellationToken ct)
    {
        var student = await studentService.GetByIdAsync(id, ct);

        if (student is null)
        {
            return NotFound();
        }

        return Ok(student);
    }

    [HttpPost]
    public async Task<IActionResult> CreateStudent(Student student, CancellationToken ct)
    {
        var result = await studentService.CreateAsync(student, ct);

        return CreatedAtAction(
            nameof(GetStudentById),
            new { id = result.Id },
            result);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateStudent(int id, Student student, CancellationToken ct)
    {
        if (id != student.Id)
        {
            return BadRequest("Route id and student id must match.");
        }

        var updated = await studentService.UpdateAsync(student, ct);

        if (updated is null)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteStudent(int id, CancellationToken ct)
    {
        var deleted = await studentService.DeleteAsync(id, ct);

        if (!deleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}