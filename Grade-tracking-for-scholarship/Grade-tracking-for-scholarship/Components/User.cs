using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace MyMauiApp.Models;

[Table("user")]
public class User : BaseModel
{
    [PrimaryKey("id", shouldInsert: false)]
    public long Id { get; set; }

    [Column("username")]
    public string Username { get; set; } = string.Empty;

    [Column("created_at")]
    public DateTime CreatedAt { get; set; }
}