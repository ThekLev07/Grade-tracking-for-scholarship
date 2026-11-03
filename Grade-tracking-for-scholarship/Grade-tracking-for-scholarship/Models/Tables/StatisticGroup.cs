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
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("type")]
    public GroupType Type { get; set; }

    [Column("threshold")]
    public float Threshold { get; set; }

    [Column("value_list")]
    public List<float> ValueList { get; set; } = new List<float>();

    [Column("subject_id")]
    public Guid SubjectId { get; set; }

    //[Reference(typeof(RequirementStatisticGroup))]
    [JsonProperty("requirement_statistic_group")]
    public List<RequirementStatisticGroup> RequirementLinks { get; set; } = new();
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
