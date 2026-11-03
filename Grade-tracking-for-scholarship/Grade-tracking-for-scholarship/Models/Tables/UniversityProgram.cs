using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("program")]
public class UniversityProgram : BaseModel
{
    public const string DeepQuery = "*,semester(*,subject(*,reqs:requirement(*),stat_groups:statistic_group!statistic_group_subject_id_fkey(*,requirement_statistic_group(*,linked_req:requirement(*))),grade_table:statistic_group!subject_grade_table_fkey(*)))";
    [PrimaryKey("id", shouldInsert: true)]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("name")]
    public string Name { get; set; } = "Unnamed Program";

    [Column("user_id")]
    public Guid UserId { get; set; }

    //[Reference(typeof(Semester))]
    [JsonProperty("semester")]
    public List<Semester> Semesters { get; set; } = new();
}
