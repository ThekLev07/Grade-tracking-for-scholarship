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

    public bool HasAnySubject()
    {
        return Subjects?.Count > 0;
    }

    public bool HasSubjectWithId(Guid subjectId)
    {
        return Subjects?.Any(s => s.Id == subjectId) ?? false;
    }

}
