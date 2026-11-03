using Grade_tracking_for_scholarship.Models.Tables;
using Supabase.Postgrest.Interfaces;

namespace Grade_tracking_for_scholarship.Models
{
    public static class SupabaseExtension
    {
        public static IPostgrestTable<UniversityProgram> SelectDeep(this IPostgrestTable<UniversityProgram> query) =>
                query.Select(UniversityProgram.DeepQuery);

        public static IPostgrestTable<Semester> SelectDeep(this IPostgrestTable<Semester> query) =>
            query.Select(Semester.DeepQuery);

        public static IPostgrestTable<Subject> SelectDeep(this IPostgrestTable<Subject> query) =>
            query.Select(Subject.DeepQuery);

        public static IPostgrestTable<StatisticGroup> SelectDeep(this IPostgrestTable<StatisticGroup> query) =>
            query.Select(StatisticGroup.DeepQuery);

        public static IPostgrestTable<Requirement> SelectDeep(this IPostgrestTable<Requirement> query) =>
            query.Select(Requirement.DeepQuery);
        public static IPostgrestTable<RequirementStatisticGroup> SelectDeep(this IPostgrestTable<RequirementStatisticGroup> query) =>
            query.Select(RequirementStatisticGroup.DeepQuery);
    }
}
