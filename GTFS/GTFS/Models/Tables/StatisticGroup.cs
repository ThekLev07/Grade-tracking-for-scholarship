using Newtonsoft.Json.Converters;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("statistic_group")]
public class StatisticGroup : BaseModel
{
    public const string DeepQuery = "*,requirement_statistic_group(*,linked_req:requirement(*))";
    [PrimaryKey("id", shouldInsert: true)]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Column("type")]
    public string TypeDbString { get; set; } = GroupType.INDIVIDUAL.ToString();

    [Column("threshold")]
    public float Threshold { get; set; }

    [Column("value_list")]
    public List<float> ValueList { get; set; } = new List<float>();

    [Column("subject_id")]
    public Guid SubjectId { get; set; }

    //[JsonProperty("requirement_statistic_group")]
    //[Reference(typeof(RequirementStatisticGroup))]
    [Column("requirement_statistic_group", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public List<RequirementStatisticGroup> ?RequirementLinks { get; set; }
    public List<Requirement> GetRequirements()
    {
        throw new NotImplementedException();
    }
    public GroupType GetType()
    {
        return TypeDbString switch
        {
            "SUM" => GroupType.SUM,
            "INDIVIDUAL" => GroupType.INDIVIDUAL,
            "GRADETABLE" => GroupType.GRADETABLE,
            _ => GroupType.INDIVIDUAL
        };
    }

    public void SetType(GroupType type)
    {
        TypeDbString = type switch
        {
            GroupType.SUM => "SUM",
            GroupType.INDIVIDUAL => "INDIVIDUAL",
            GroupType.GRADETABLE => "GRADETABLE",
            _ => "INDIVIDUAL"
        };
    }
}

[JsonConverter(typeof(StringEnumConverter))]
public enum GroupType
{
    [EnumMember(Value = "SUM")]
    SUM,

    [EnumMember(Value = "INDIVIDUAL")]
    INDIVIDUAL,

    [EnumMember(Value = "GRADETABLE")]
    GRADETABLE,
}
