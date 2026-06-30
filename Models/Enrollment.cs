namespace UniversityTasksDbFirstApi.Models;

public partial class Enrollment
{
    public int EnrollmentId { get; set; }
    public int StudentId { get; set; }
    public int CourseId { get; set; }
    public string EnrolledAt { get; set; } = null!;
    public string Status { get; set; } = null!;

    public virtual Course Course { get; set; } = null!;
    public virtual Student Student { get; set; } = null!;
}
