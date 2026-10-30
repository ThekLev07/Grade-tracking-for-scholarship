using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("subject_templates")]
public class SubjectTemplate : BaseModel
{
    [PrimaryKey("id", shouldInsert: false)]
    public Guid Id { get; set; }

    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("credit")]
    public int Credit { get; set; }

    [Column("grade_table")]
    public Guid? GradeTableId { get; set; }
}