using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("subject_templates")]
public class SubjectTemplate : BaseModel
{
    [PrimaryKey("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Column("semester_id")]
    public Guid SemesterId { get; set; }

    [Column("name")]
    public string Name { get; set; } = "Unnamed Subject";

    [Column("credit")]
    public int Credit { get; set; }

    [Column("requirement", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public List<Requirement>? Requirements { get; set; }

    [Column("statistic_group", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public List<StatisticGroup>? StatisticGroups { get; set; }

    [Column("grade_table", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public StatisticGroup? GradeTable { get; set; }
}