using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("user")]
public class User : BaseModel
{
    [PrimaryKey("id", shouldInsert: true)]
    public Guid Id { get; set; }

    [Column("email")]
    public string Email { get; set; } = string.Empty;

    [Column("username")]
    public string Username { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }

    [Column("type")]
    public string TypeDbString { get; set; } = UserType.NORMAL.ToString();
    new public UserType GetType()
    {
        return TypeDbString switch
        {
            "NORMAL" => UserType.NORMAL,
            "PREMIUM" => UserType.PREMIUM,
            "TEMPLATE" => UserType.TEMPLATE,
            _ => UserType.NORMAL
        };
    }

    public void SetType(UserType type)
    {
        TypeDbString = type switch
        {
            UserType.NORMAL => "NORMAL",
            UserType.PREMIUM => "PREMIUM",
            UserType.TEMPLATE => "TEMPLATE",
            _ => "NORMAL"
        };
    }
}



[JsonConverter(typeof(StringEnumConverter))]
public enum UserType
{
    [EnumMember(Value = "NORMAL")]
    NORMAL,

    [EnumMember(Value = "PREMIUM")]
    PREMIUM,

    [EnumMember(Value = "TEMPLATE")]
    TEMPLATE
}