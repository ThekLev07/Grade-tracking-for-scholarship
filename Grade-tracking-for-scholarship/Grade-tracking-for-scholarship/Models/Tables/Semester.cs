using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("semester")]
public class Semester : BaseModel
{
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

    [Reference(typeof(Subject))]
    public List<Subject> Subjects { get; set; } = new();
}
