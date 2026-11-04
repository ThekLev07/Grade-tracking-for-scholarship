using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;


namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("requirement_statistic_group")]
public class RequirementStatisticGroup : BaseModel
{
    public const string DeepQuery = "*,linked_req:requirement(*),statistic_group(*)";
    [PrimaryKey("requirement_id", shouldInsert: true)]
    public Guid RequirementId { get; set; }

    [PrimaryKey("statistic_group_id", shouldInsert: true)]
    public Guid StatisticGroupId { get; set; }

    ////[Reference(typeof(Requirement))]
    //[JsonProperty("linked_req")]
    //public Requirement? Requirement { get; set; }

    ////[Reference(typeof(StatisticGroup))]
    //[JsonProperty("statistic_group")]
    //public StatisticGroup? StatisticGroup { get; set; }
}