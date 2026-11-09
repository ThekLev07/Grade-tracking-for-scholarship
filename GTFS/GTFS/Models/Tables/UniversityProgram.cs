using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("program")]
public class UniversityProgram : BaseModel
{
    public const string DeepQuery = "*,semester(*,subject(*,requirement(*),statistic_group(*,requirement_statistic_group(*))))";

    [PrimaryKey("id", shouldInsert: true)]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Column("name")]
    public string Name { get; set; } = "Unnamed Program";

    [Column("user_id")]
    public Guid UserId { get; set; }

    //[JsonIgnore]
    [Column("semester", ignoreOnInsert: true, ignoreOnUpdate: true)]
    //[Reference(typeof(Semester))]
    public List<Semester> ?Semesters { get; set; }
    //public bool ShouldSerializeSemesters() => false;
}
