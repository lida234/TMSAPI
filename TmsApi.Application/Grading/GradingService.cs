namespace TmsApi.Application.Grading;

public class GradingService
{
    public const decimal DistinctionThreshold = 70m;
    public const decimal PassThreshold = 50m;

    // Maps one score against one maximum score.
    public GradeLevel CalculateLetterGrade(
        decimal score,
        decimal maxScore)
    {
        if (maxScore <= 0m || score < 0m || score > maxScore)
        {
            return GradeLevel.Invalid;
        }

        var percentage = score / maxScore * 100m;

        if (percentage >= DistinctionThreshold)
        {
            return GradeLevel.Distinction;
        }

        if (percentage >= PassThreshold)
        {
            return GradeLevel.Pass;
        }

        return GradeLevel.Fail;
    }

    // Maps an Enrollment.Grade percentage to a GradeLevel.
    // A null grade is considered Invalid.
    public GradeLevel CalculateFromEnrollmentGrade(
        decimal? enrollmentGradePercent)
    {
        if (enrollmentGradePercent is null)
        {
            return GradeLevel.Invalid;
        }

        return CalculateLetterGrade(
            enrollmentGradePercent.Value,
            maxScore: 100m);
    }
}