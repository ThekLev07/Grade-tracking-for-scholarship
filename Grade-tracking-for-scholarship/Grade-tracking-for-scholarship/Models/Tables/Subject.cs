using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("subject")]
public class Subject : BaseModel
{
    [PrimaryKey("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("semester_id")]
    public Guid SemesterId { get; set; }

    [Column("name")]
    public string Name { get; set; } = "Unnamed Subject";

    [Column("completed")]
    public bool Completed { get; set; } = false;

    [Column("credit")]
    public int Credit { get; set; }

    [Column("grade_table_id")]
    public Guid GradeTableId { get; set; }

    [Reference(typeof(Requirement))]
    public List<Requirement> Requirements { get; set; } = new();

    [Reference(typeof(StatisticGroup))]
    public List<StatisticGroup> StatisticGroups { get; set; } = new();

    [Reference(typeof(StatisticGroup))]
    public StatisticGroup? GradeTable { get; set; }
}
