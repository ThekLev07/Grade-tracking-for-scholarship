using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;


namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("requirement_statistic_group")]
public class RequirementStatisticGroup : BaseModel
{
    [PrimaryKey("requirement_id", shouldInsert: true)]
    public Guid RequirementId { get; set; }

    [PrimaryKey("statistic_group_id", shouldInsert: true)]
    public Guid StatisticGroupId { get; set; }

    [Reference(typeof(Requirement))]
    public Requirement? Requirement { get; set; }

    [Reference(typeof(StatisticGroup))]
    public StatisticGroup? StatisticGroup { get; set; }
}