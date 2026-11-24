using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("requirement_templates")]
public class RequirementTemplate : BaseModel
{
    public const string DeepQuery = "*";
    [PrimaryKey("id", shouldInsert: true)]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Column("subject_id")]
    public Guid SubjectId { get; set; }

    [Column("name")]
    public string Name { get; set; } = "Unnamed Requirement";

    [Column("max_score")]
    public float MaxScore { get; set; }

    [Column("type")]
    public string TypeDbString { get; set; } = RequirementType.MIXED.ToString();

    public RequirementType GetType()
    {
        return TypeDbString switch
        {
            "ORAL" => RequirementType.ORAL,
            "WRITTEN" => RequirementType.WRITTEN,
            "MIXED" => RequirementType.MIXED,
            "TEST" => RequirementType.TEST,
            "TASK" => RequirementType.TASK,
            _ => RequirementType.MIXED
        };
    }

    public void SetType(RequirementType type)
    {
        TypeDbString = type switch
        {
            RequirementType.ORAL => "ORAL",
            RequirementType.WRITTEN => "WRITTEN",
            RequirementType.MIXED => "MIXED",
            RequirementType.TEST => "TEST",
            RequirementType.TASK => "TASK",
            _ => "MIXED"
        };
    }

    [Column("requirement_statistic_group", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public List<RequirementStatisticGroup>? StatisticGroupLinks { get; set; }

}
