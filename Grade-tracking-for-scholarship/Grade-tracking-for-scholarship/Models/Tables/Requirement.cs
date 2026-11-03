using Newtonsoft.Json.Converters;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System.Runtime.Serialization;
using Newtonsoft.Json;

namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("requirement")]
public class Requirement : BaseModel
{
    public const string DeepQuery = "*";
    [PrimaryKey("id", shouldInsert: true)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("subject_id")]
    public Guid SubjectId { get; set; }

    [Column("result")]
    public float Result { get; set; }

    [Column("predicted_result")]
    public float PredictedResult { get; set; }

    [Column("name")]
    public string Name { get; set; } = "Unnamed Requirement";

    [Column("location")]
    public string Location { get; set; } = String.Empty;

    [Column("max_score")]
    public float MaxScore { get; set; }

    [Column("duration")]
    public int Duration { get; set; }

    [Column("time")]
    public DateTime Time { get; set; }

    [Column("type")]
    public RequirementType Type { get; set; }

    [Reference(typeof(RequirementStatisticGroup))]
    public List<RequirementStatisticGroup> StatisticGroupLinks { get; set; } = new();
}


[JsonConverter(typeof(StringEnumConverter))]
public enum RequirementType
{
    [EnumMember(Value = "ORAL")]
    ORAL,

    [EnumMember(Value = "WRITTEN")]
    WRITTEN,

    [EnumMember(Value = "MIXED")]
    MIXED,

    [EnumMember(Value = "TEST")]
    TEST,

    [EnumMember(Value = "TASK")]
    TASK
}
