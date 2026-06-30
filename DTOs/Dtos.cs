namespace UniversityTasksDbFirstApi.DTOs;

public record CourseDto(
    int CourseId,
    string Code,
    string Name,
    int Credits,
    bool IsActive,
    int AssignmentCount
);

public record AssignmentDto(
    int AssignmentId,
    string Title,
    DateTime DueDate,
    int MaxPoints,
    bool IsPublished,
    int SubmissionCount
);

public record EnrollmentDto(
    int EnrollmentId,
    int CourseId,
    string CourseCode,
    string CourseName,
    string EnrolledAt,
    string Status
);

public record SubmissionSummaryDto(
    int SubmissionId,
    int AssignmentId,
    string AssignmentTitle,
    string RepositoryUrl,
    DateTime SubmittedAt,
    int? Score,
    string Status
);

public record StudentDashboardDto(
    int StudentId,
    string IndexNumber,
    string FullName,
    bool IsActive,
    List<EnrollmentDto> Enrollments,
    List<SubmissionSummaryDto> Submissions
);

public record SubmissionDto(
    int SubmissionId,
    int StudentId,
    string StudentFullName,
    int AssignmentId,
    string AssignmentTitle,
    string RepositoryUrl,
    DateTime SubmittedAt,
    int? Score,
    string? Feedback,
    string Status
);

public record CreateSubmissionDto(
    int AssignmentId,
    int StudentId,
    string RepositoryUrl
);

public record GradeSubmissionDto(
    int Score,
    string? Feedback
);
