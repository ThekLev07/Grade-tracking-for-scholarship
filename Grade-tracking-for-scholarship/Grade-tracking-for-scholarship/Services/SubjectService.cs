using Grade_tracking_for_scholarship.Models;

namespace Grade_tracking_for_scholarship.Services
{
    public class SubjectService : ISubjectService
    {
        public Subject CreateSubject(string name, int creditCount)
        {
            return new Subject(name, creditCount);
        }

        public bool AddRequirements(Subject subject, params Requirement[] requirements)
        {
            return subject.AddRequirement(requirements);
        }

        public bool AddRequirementGroups(Subject subject, params IRequirementGroup[] requirementGroups)
        {
            return subject.AddRequirementGroup(requirementGroups);
        }

        public bool AddScoreForRequirement(Subject subject, int requirementId, float score)
        {
            return subject.AddScoreForRequirement(requirementId, score);
        }

        public bool CheckSatisfaction(Subject subject)
        {
            return subject.CheckSatisfaction();
        }

        public IReadOnlyList<Requirement> BuildDefaultRequirements()
        {
            return
            [
                new Requirement(RequirementTypes.TEST, "ZH1", 1),
                new Requirement(RequirementTypes.TEST, "ZH2", 2),
                new Requirement(RequirementTypes.TEST, "ZH3", 3),
                new Requirement(RequirementTypes.ORAL, "FinalExam", 4)
            ];
        }
    }
}
