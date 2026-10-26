using Grade_tracking_for_scholarship.Models;

namespace Grade_tracking_for_scholarship.Services
{
    public interface ISubjectService
    {
        Subject CreateSubject(string name, int creditCount);
        bool AddRequirements(Subject subject, params Requirement[] requirements);
        bool AddRequirementGroups(Subject subject, params IRequirementGroup[] requirementGroups);
        bool AddScoreForRequirement(Subject subject, int requirementId, float score);
        bool CheckSatisfaction(Subject subject);
        IReadOnlyList<Requirement> BuildDefaultRequirements();
    }
}
