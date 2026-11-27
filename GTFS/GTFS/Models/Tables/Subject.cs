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

    public float GetGrade(CalculationMetric metric)
    {
        if (GradeTable == null || GradeTable.ValueList.Count == 0 )
        {
            return 0.0f;
        }
        float total;
        if (metric == CalculationMetric.ACTUAL)
        {
            if((bool)(Requirements?.Any(r => r.Result == -1)))
            {
                return 0;
            }
            total = Requirements?.Sum(r => r.Result) ?? 0.0f;
        }
        else if(metric == CalculationMetric.PREDICTED)
        {
            total = Requirements?.Sum(r => r.PredictedResult) ?? 0.0f;
        }
        else
        {
            float actualTotal = Requirements?.Where(req => req.Result != -1).Sum(r => r.Result) ?? 0.0f;
            float predictedTotal = Requirements?.Where(req => req.PredictedResult != -1 && req.Result == -1).Sum(r => r.PredictedResult) ?? 0.0f;
            total = actualTotal + predictedTotal;
        }
        for(int i = 0; i < GradeTable.ValueList.Count; i++)
        {
            float threshold = GradeTable.ValueList[i];
            if (total < threshold)
            {
                return GetRealGradeFromGradetablePosition(i);//i+1;
            }
        }
        return GetRealGradeFromGradetablePosition(GradeTable.ValueList.Count); //GradeTable.ValueList.Count+1;
    }

    int GetRealGradeFromGradetablePosition(int gradetablePosition)
    {
        switch (GradeTable.ValueList.Count)
        {
            case 1:
                return (gradetablePosition == 0) ? 1 : 5;
            case 2:
                return (gradetablePosition == 0) ? 1 : (gradetablePosition == 1) ? 3 : 5;
            case 4:
                return gradetablePosition+1;
            default:
                return 0;
        }
    }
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
public enum CalculationMetric
{
    ACTUAL,
    MIXED,
    PREDICTED
}
