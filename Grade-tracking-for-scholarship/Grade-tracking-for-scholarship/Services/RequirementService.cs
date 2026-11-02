using Grade_tracking_for_scholarship.Models.Tables;
using Supabase;
using Supabase.Interfaces;

namespace Grade_tracking_for_scholarship.Services
{
    public class RequirementService : IRequirementService
    {
        private readonly Client supabaseClient;

        public RequirementService(Client supabaseClient)
        {
            this.supabaseClient = supabaseClient;
        }

        public async Task<Subject> AddRequirementToGroup(Guid groupId, Guid requirementId)
        {
            var groupRes = await supabaseClient
                .From<StatisticGroup>()
                .Where(g => g.Id == groupId)
                .Get();
            StatisticGroup? existingGroup = groupRes.Models.FirstOrDefault();
            if (existingGroup == null)
            {
                throw new Exception("Statistic group not found");
            }
            var requirementRes = await supabaseClient
                .From<Requirement>()
                .Where(r => r.Id == requirementId)
                .Get();
            Requirement? existingRequirement = requirementRes.Models.FirstOrDefault();
            if (existingRequirement == null)
            {
                throw new Exception("Requirement not found");
            }
            if (existingRequirement.StatisticGroupLinks.Any(link => link.StatisticGroupId == groupId))
            {
                var subjectRes = await supabaseClient
                    .From<Subject>()
                    .Where(s => s.Id == existingRequirement.SubjectId)
                    .Get();
                return subjectRes.Models.FirstOrDefault(); //Already linked
            }
            var link = new RequirementStatisticGroup
            {
                RequirementId = requirementId,
                StatisticGroupId = groupId
            };
            await supabaseClient.From<RequirementStatisticGroup>().Insert(link);
            var finalRes = await supabaseClient
                .From<Subject>()
                .Where(s => s.Id == existingRequirement.SubjectId)
                .Get();
            return finalRes.Models.FirstOrDefault();
        }

        public async Task<StatisticGroup> CreateGradeTable(Guid subjectId, List<float> value_list)
        {
           var subjectRes = await supabaseClient
                .From<Subject>()
                .Where(s => s.Id == subjectId)
                .Get();
            Subject? existingSubject = subjectRes.Models.FirstOrDefault();
            if (existingSubject == null)
            {
                throw new Exception("Subject not found");
            }
            StatisticGroup newGradeTable = new StatisticGroup()
            {
                Type = GroupType.GRADETABLE,
                Threshold = -1,
                ValueList = value_list,
                SubjectId = subjectId
            };
            await supabaseClient.From<StatisticGroup>().Insert(newGradeTable);
            var updatedSubjectRes = await supabaseClient
                .From<Subject>()
                .Where(s => s.Id == subjectId)
                .Get();
            return updatedSubjectRes.Models.First().GradeTable;
        }

        public async Task<Requirement> CreateRequirement(Guid subjectId, RequirementType type, string name, float maxScore = -1, float score = -1)
        {
            var subjectRes = await supabaseClient
                .From<Subject>()
                .Where(s => s.Id == subjectId)
                .Get();
            Subject? existingSubject = subjectRes.Models.FirstOrDefault();
            if (existingSubject == null)
            {
                throw new Exception("Subject not found");
            }
            if (existingSubject.Requirements.Any(r => r.Name == name))
            {
                throw new Exception("Requirement with this name already exists in the subject");
            }
            Requirement newRequirement = new Requirement()
            {
                Id = Guid.NewGuid(),
                Type = type,
                Name = name,
                MaxScore = maxScore,
                Result = score,
                SubjectId = subjectId
            };
            await supabaseClient.From<Requirement>().Insert(newRequirement);
            return newRequirement;
        }

        public async Task<StatisticGroup> CreateStatisticGroup(Guid subjectId, GroupType type, float threshold)
        {
            var subjectRes = await supabaseClient
                .From<Subject>()
                .Where(s => s.Id == subjectId)
                .Get();
            Subject? existingSubject = subjectRes.Models.FirstOrDefault();
            if (existingSubject == null)
            {
                throw new Exception("Subject not found");
            }
            if (type == GroupType.GRADETABLE)
            {
                throw new Exception("Use CreateGradeTable method to create a grade table");
            }
            StatisticGroup newStatisticGroup = new StatisticGroup()
            {
                Id = Guid.NewGuid(),
                Type = type,
                Threshold = threshold,
                ValueList = new List<float>(),
                SubjectId = subjectId
                
            };
            await supabaseClient.From<StatisticGroup>().Insert(newStatisticGroup);
            var updatedSubjectRes = await supabaseClient
                .From<Subject>()
                .Where(s => s.Id == subjectId)
                .Get();
            return updatedSubjectRes.Models.First().StatisticGroups.Find(sg => sg.Id == newStatisticGroup.Id);
        }

        public async Task<StatisticGroup> ModifyGradeTable(Guid subjectId, List<float> value_list)
        {
            throw new NotImplementedException();
        }

        public async Task<Requirement> ModifyRequirement(Guid requirementId, RequirementType? type, string name = "", float maxScore = -1, float score = -1)
        {
            throw new NotImplementedException();
        }

        public async Task<StatisticGroup> ModifyStatisticGroup(Guid groupId, GroupType? type = null, float? threshold = -1)
        {
            throw new NotImplementedException();
        }

        public async Task<StatisticGroup> RemoveGradeTableFromSubject(Guid subjectId, Guid gradeTableId)
        {
            throw new NotImplementedException();
        }

        public async Task<Subject> RemoveRequirementFromGroup(Guid groupId, Guid requirementId)
        {
            throw new NotImplementedException();
        }

        public async Task<Subject> RemoveRequirementFromSubject(Guid semesterId, Guid requirementId)
        {
            throw new NotImplementedException();
        }

        public async Task<StatisticGroup> RemoveStatisticGroupFromSubject(Guid subjectId, Guid groupId)
        {
            throw new NotImplementedException();
        }
    }
}
