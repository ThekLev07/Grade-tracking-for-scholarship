using Grade_tracking_for_scholarship.Models;

namespace Grade_tracking_for_scholarship.Services
{
    public class SubjectService : ISubjectService
    {
        public bool AddGradeTable(Guid subjectId, Guid gradeTableId)
        {
            throw new NotImplementedException();
        }

        public bool AddRequirementGroups(Guid subjectId, params Guid[] requirementGroupIds)
        {
            throw new NotImplementedException();
        }

        public bool AddRequirements(Guid subjectId, params Guid[] requirementIds)
        {
            throw new NotImplementedException();
        }

        public bool CheckSatisfaction(Guid subjectId)
        {
            throw new NotImplementedException();
        }

        public Guid CreateSubject(string name, int creditCount)
        {
            throw new NotImplementedException();
        }

        public GradeTable GetGradeTable(Guid subjectId)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<RequirementGroup> GetRequirementGroups(Guid subjectId)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<Models.Tables.Requirement> GetRequirements(Guid subjectId)
        {
            throw new NotImplementedException();
        }
    }
}
