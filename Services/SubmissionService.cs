using Microsoft.EntityFrameworkCore;
using UniversityTasksDbFirstApi.Data;
using UniversityTasksDbFirstApi.DTOs;
using UniversityTasksDbFirstApi.Models;

namespace UniversityTasksDbFirstApi.Services;

public class SubmissionService
{
    private readonly UniversityTasksDbContext _db;

    public SubmissionService(UniversityTasksDbContext db)
    {
        _db = db;
    }

    public async Task<(Submission? submission, string? error, int statusCode)> CreateAsync(CreateSubmissionDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.RepositoryUrl) || !dto.RepositoryUrl.StartsWith("https://"))
            return (null, "RepositoryUrl jest wymagany i musi zaczynać się od https://", 400);

        var student = await _db.Students.FindAsync(dto.StudentId);
        if (student == null)
            return (null, $"Student o id {dto.StudentId} nie istnieje.", 404);

        if (!student.IsActive)
            return (null, "Student jest nieaktywny.", 400);

        var assignment = await _db.Assignments.Include(a => a.Course).FirstOrDefaultAsync(a => a.AssignmentId == dto.AssignmentId);
        if (assignment == null)
            return (null, $"Zadanie o id {dto.AssignmentId} nie istnieje.", 404);

        if (!assignment.IsPublished)
            return (null, "Zadanie nie jest opublikowane.", 400);

        var isEnrolled = await _db.Enrollments.AnyAsync(e =>
            e.StudentId == dto.StudentId &&
            e.CourseId == assignment.CourseId &&
            (e.Status == "Active" || e.Status == "Completed"));

        if (!isEnrolled)
            return (null, "Student nie jest zapisany na kurs, do którego należy to zadanie.", 400);

        var alreadySubmitted = await _db.Submissions.AnyAsync(s =>
            s.AssignmentId == dto.AssignmentId && s.StudentId == dto.StudentId);

        if (alreadySubmitted)
            return (null, "Student już oddał to zadanie.", 409);

        var now = DateTime.UtcNow;
        var status = assignment.IsOverdue(now) ? "Late" : "Submitted";

        var submission = new Submission
        {
            AssignmentId = dto.AssignmentId,
            StudentId = dto.StudentId,
            RepositoryUrl = dto.RepositoryUrl,
            SubmittedAt = now,
            Status = status
        };

        _db.Submissions.Add(submission);
        await _db.SaveChangesAsync();

        return (submission, null, 201);
    }

    public async Task<(bool success, string? error, int statusCode)> GradeAsync(int submissionId, GradeSubmissionDto dto)
    {
        var submission = await _db.Submissions
            .Include(s => s.Assignment)
            .FirstOrDefaultAsync(s => s.SubmissionId == submissionId);

        if (submission == null)
            return (false, $"Rozwiązanie o id {submissionId} nie istnieje.", 404);

        if (dto.Score < 0)
            return (false, "Punkty nie mogą być ujemne.", 400);

        if (dto.Score > submission.Assignment.MaxPoints)
            return (false, $"Punkty nie mogą przekraczać {submission.Assignment.MaxPoints}.", 400);

        submission.Score = dto.Score;
        submission.Feedback = dto.Feedback;
        submission.Status = "Graded";

        await _db.SaveChangesAsync();
        return (true, null, 200);
    }

    public async Task<(bool success, string? error, int statusCode)> DeleteAsync(int submissionId)
    {
        var submission = await _db.Submissions.FindAsync(submissionId);
        if (submission == null)
            return (false, $"Rozwiązanie o id {submissionId} nie istnieje.", 404);

        if (submission.Status == "Graded")
            return (false, "Nie można usunąć ocenionego rozwiązania.", 400);

        _db.Submissions.Remove(submission);
        await _db.SaveChangesAsync();
        return (true, null, 204);
    }
}
