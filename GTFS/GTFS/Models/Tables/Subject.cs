using Newtonsoft.Json;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace Grade_tracking_for_scholarship.Models.Tables;

[Table("subject")]
public class Subject : BaseModel
{
    public const string DeepQuery = "*,reqs:requirement(*),stat_groups:statistic_group!statistic_group_subject_id_fkey(*,requirement_statistic_group(*,linked_req:requirement(*))),grade_table:statistic_group!subject_grade_table_fkey(*)";
    [PrimaryKey("id")]
    public Guid Id { get; set; } = Guid.CreateVersion7();

    [Column("semester_id")]
    public Guid SemesterId { get; set; }

    [Column("name")]
    public string Name { get; set; } = "Unnamed Subject";

    [Column("completed")]
    public bool Completed { get; set; } = false;

    [Column("credit")]
    public int Credit { get; set; }

    [Column("requirement", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public List<Requirement> ?Requirements { get; set; }

    [Column("statistic_group", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public List<StatisticGroup> ?StatisticGroups { get; set; }

    [Column("grade_table", ignoreOnInsert: true, ignoreOnUpdate: true)]
    public StatisticGroup? GradeTable { get; set; }

    public bool HasAnyRequirement()
    {
        return Requirements?.Count > 0;
    }

    public bool HasAnyStatisticGroup()
    {
        return StatisticGroups?.Count > 0;
    }

    public bool HasGradeTable()
    {
        return GradeTable != null;
    }

    public bool HasRequirementWithId(Guid requirementId)
    {
        return Requirements?.Any(r => r.Id == requirementId) ?? false;
    }

    public bool HasStatisticGroupWithId(Guid statisticGroupId)
    {
        return StatisticGroups?.Any(sg => sg.Id == statisticGroupId) ?? false;
    }

    public bool HasGradeTableWithId(Guid gradeTableId)
    {
        return GradeTable?.Id == gradeTableId;
    }
}
