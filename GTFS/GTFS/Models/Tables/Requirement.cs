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
    public Guid Id { get; set; } = Guid.CreateVersion7();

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

    //[JsonProperty("requirement_statistic_group")]
    //[Reference(typeof(RequirementStatisticGroup))]
    [Column("requirement_statistic_group", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public List<RequirementStatisticGroup> ?StatisticGroupLinks { get; set; }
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
