using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;

namespace UniversityTasksDbFirstApi.Controllers;

[ApiController]
[Route("api/students")]
public class StudentsController : ControllerBase
{
    private readonly UniversityTasksDbContext _db;

    public StudentsController(UniversityTasksDbContext db)
    {
        _db = db;
    }

    [HttpGet("{idStudent}/dashboard")]
    public async Task<IActionResult> GetDashboard(int idStudent)
    {
        var dashboard = await _db.Students
            .AsNoTracking()
            .Where(s => s.StudentId == idStudent)
            .Select(s => new StudentDashboardDto(
                s.StudentId,
                s.IndexNumber,
                s.FirstName + " " + s.LastName,
                s.IsActive,
                s.Enrollments.Select(e => new EnrollmentDto(
                    e.EnrollmentId,
                    e.CourseId,
                    e.Course.Code,
                    e.Course.Name,
                    e.EnrolledAt,
                    e.Status
                )).ToList(),
                s.Submissions.Select(sub => new SubmissionSummaryDto(
                    sub.SubmissionId,
                    sub.AssignmentId,
                    sub.Assignment.Title,
                    sub.RepositoryUrl,
                    sub.SubmittedAt,
                    sub.Score,
                    sub.Status
                )).ToList()
            ))
            .FirstOrDefaultAsync();

        if (dashboard == null)
            return NotFound($"Student o id {idStudent} nie istnieje.");

        return Ok(dashboard);
    }
}
