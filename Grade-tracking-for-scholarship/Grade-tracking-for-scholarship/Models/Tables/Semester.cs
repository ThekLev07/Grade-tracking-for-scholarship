using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("semester")]
public class Semester : BaseModel
{
    public const string DeepQuery = "*,subject(*,reqs:requirement(*),stat_groups:statistic_group!statistic_group_subject_id_fkey(*,requirement_statistic_group(*,linked_req:requirement(*))),grade_table:statistic_group!subject_grade_table_fkey(*))";
    [PrimaryKey("id")]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("program_id")]
    public Guid ProgramId { get; set; }

    [Column("year")]
    public int Year { get; set; }

    [Column("fall")]
    public bool Fall { get; set; }

    [Column("number")]
    public int Number { get; set; }

    //[Reference(typeof(Subject))]
    //[JsonProperty("subject")]
    [Reference(typeof(Subject))]
    public List<Subject> Subjects { get; set; } = new();
    //public bool ShouldSerializeSubjects() => false;
}
