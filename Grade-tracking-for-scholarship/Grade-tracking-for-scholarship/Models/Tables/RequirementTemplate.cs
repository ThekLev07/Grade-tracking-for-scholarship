using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Grade_tracking_for_scholarship.Models.Tables
{
    [Table("requirement_templates")]
    public class RequirementTemplate : BaseModel
    {
        [PrimaryKey("id", shouldInsert: false)]
        public Guid Id { get; set; }

        [Column("subject_id")]
        public Guid SubjectId { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("max_score")]
        public float MaxScore { get; set; }

        [Column("type")]
        public RequirementType Type { get; set; }

    }

}
