using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("semester")]
public class Semester : BaseModel
{
    public const string DeepQuery = "*,subject(*,requirement(*),statistic_group(*,requirement_statistic_group(*)))";
    [PrimaryKey("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Column("program_id")]
    public Guid ProgramId { get; set; }

    [Column("year")]
    public int Year { get; set; }

    [Column("fall")]
    public bool Fall { get; set; }

    [Column("number")]
    public int Number { get; set; }

    [Column("subject", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public List<Subject> ?Subjects { get; set; }

    public string ProgramName = string.Empty;

    public float GetGradedCredits(CalculationMetric metric)
    {
        if (Subjects == null || Subjects.Count == 0)
        {
            return 0.0f;
        }
        float totalCredits = Subjects.Where(s => (int)s.GetGrade(metric) != 0).Sum(s => s.Credit * s.GetGrade(metric));
        return totalCredits;
    }

    public float GetCreditCount(CalculationMetric metric)
    {
        if (Subjects == null || Subjects.Count == 0)
        {
            return 0.0f;
        }
        float totalCredits = Subjects.Where(s => (int)s.GetGrade(metric) != 0).Sum(s => s.Credit);
        return totalCredits;
    }
    public float GetCompletedCreditCount(CalculationMetric metric)
    {
        if (Subjects == null || Subjects.Count == 0)
        {
            return 0.0f;
        }
        float totalCredits = Subjects.Where(s => (int)s.GetGrade(metric) != 0).Sum(s => s.Credit);
        return totalCredits;
    }

    public float GetAverage(CalculationMetric metric)
    {
        if (Subjects == null || Subjects.Count == 0)
        {
            return 0.0f;
        }
        float total = Subjects.Sum(s => s.GetGrade(metric));
        int finishedSubjects = Subjects.Count(s => (int)s.GetGrade(metric) > 0);
        if (finishedSubjects == 0) return 0;
        return total / finishedSubjects;
    }

    public float GetWeightedAverage(CalculationMetric metric)
    {
        if (Subjects == null || Subjects.Count == 0)
        {
            return 0.0f;
        }
        float totalCredits = Subjects.Sum(s => s.Credit);
        if (totalCredits == 0)
        {
            return 0.0f;
        }
        float weightedGradeSum = Subjects.Sum(s => s.GetGrade(metric) * s.Credit);
        return weightedGradeSum / totalCredits;
    }

    public float GetCreditIndex(CalculationMetric metric)
    {
        if (Subjects == null || Subjects.Count == 0)
        {
            return 0.0f;
        }
        float weightedGradeSum = Subjects.Sum(s => s.GetGrade(metric) * s.Credit);
        return weightedGradeSum / 30;
    }

    public bool HasAnySubject()
    {
        return Subjects?.Count > 0;
    }

    public bool HasSubjectWithId(Guid subjectId)
    {
        return Subjects?.Any(s => s.Id == subjectId) ?? false;
    }

}
