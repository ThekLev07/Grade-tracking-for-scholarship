using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("program")]
public class UniversityProgram : BaseModel
{
    public const string DeepQuery = "*,semester(*,subject(*,requirement(*),statistic_group(*,requirement_statistic_group(*))))";

    [PrimaryKey("id", shouldInsert: true)]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Column("name")]
    public string Name { get; set; } = "Unnamed Program";

    [Column("user_id")]
    public Guid UserId { get; set; }

    [Column("semester", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public List<Semester> ?Semesters { get; set; }

    public float GetAccumulatedAverage(CalculationMetric metric)
    {
        if (Semesters == null || Semesters.Count == 0)
        {
            return 0.0f;
        }
        float total = Semesters.Where(s => s.GetCreditCount(metric) != 0 && s.GetGradedCredits(metric) != 0).Sum(s => s.GetGradedCredits(metric)/s.GetCreditCount(metric));
        return total;
    }

    public float GetAccumulatedCreditIndex(CalculationMetric metric)
    {
        if (Semesters == null || Semesters.Count == 0)
        {
            return 0.0f;
        }
        float totalCredits = Semesters.Sum(s => s.GetGradedCredits(metric) / (30 * Semesters.Where(sem => sem.Subjects != null && sem.Subjects.Count > 0).Count()));
        return totalCredits;
    }
    public bool HasAnySemester()
    {
        return Semesters?.Count > 0;
    }

    public bool HasSemesterWithId(Guid semesterId)
    {
        return Semesters?.Any(s => s.Id == semesterId) ?? false;
    }

}
