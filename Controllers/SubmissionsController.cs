using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Services;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/submissions")]
public class SubmissionsController : ControllerBase
{
    private readonly UniversityTasksDbContext _db;
    private readonly SubmissionService _service;

    public SubmissionsController(UniversityTasksDbContext db, SubmissionService service)
    {
        _db = db;
        _service = service;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateSubmissionDto dto)
    {
        var (submission, error, statusCode) = await _service.CreateAsync(dto);

        if (error != null)
            return StatusCode(statusCode, new { error });

        var result = await _db.Submissions
            .AsNoTracking()
            .Where(s => s.SubmissionId == submission!.SubmissionId)
            .Select(s => new SubmissionDto(
                s.SubmissionId,
                s.StudentId,
                s.Student.FirstName + " " + s.Student.LastName,
                s.AssignmentId,
                s.Assignment.Title,
                s.RepositoryUrl,
                s.SubmittedAt,
                s.Score,
                s.Feedback,
                s.Status
            ))
            .FirstAsync();

        return StatusCode(201, result);
    }

    [HttpPut("{idSubmission}/grade")]
    public async Task<IActionResult> Grade(int idSubmission, [FromBody] GradeSubmissionDto dto)
    {
        var (success, error, statusCode) = await _service.GradeAsync(idSubmission, dto);

        if (!success)
            return StatusCode(statusCode, new { error });

        var result = await _db.Submissions
            .AsNoTracking()
            .Where(s => s.SubmissionId == idSubmission)
            .Select(s => new SubmissionDto(
                s.SubmissionId,
                s.StudentId,
                s.Student.FirstName + " " + s.Student.LastName,
                s.AssignmentId,
                s.Assignment.Title,
                s.RepositoryUrl,
                s.SubmittedAt,
                s.Score,
                s.Feedback,
                s.Status
            ))
            .FirstAsync();

        return Ok(result);
    }

    [HttpDelete("{idSubmission}")]
    public async Task<IActionResult> Delete(int idSubmission)
    {
        var (success, error, statusCode) = await _service.DeleteAsync(idSubmission);

        if (!success)
            return StatusCode(statusCode, new { error });

        return NoContent();
    }
}
