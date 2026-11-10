using Grade_tracking_for_scholarship.Models.Tables;
using Supabase;
using Supabase.Interfaces;

namespace Grade_tracking_for_scholarship.Services
{
    public class RequirementService : IRequirementService
    {
        private readonly Client supabaseClient;
        private readonly IQuerryService querryService;
        private readonly DataStorageService dsService;

        public RequirementService(Client supabaseClient, IQuerryService querryService, DataStorageService dsService)
        {
            this.supabaseClient = supabaseClient;
            this.querryService = querryService;
            this.dsService = dsService;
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
                return await querryService.GetFullSubject(subjectRes.Models.First().Id); //Already linked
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
            return await querryService.GetFullSubject(finalRes.Models.First().Id);
        }

        public async Task<StatisticGroup> CreateGradeTable(Guid subjectId, List<float> value_list)
        {
           var subjectRes = await supabaseClient
                .From<Subject>()
                .Where(s => s.Id == subjectId)
                .Get();
            Subject? existingSubject = subjectRes.Models.FirstOrDefault();
            existingSubject.Requirements ??= new List<Requirement>();
            if (existingSubject == null)
            {
                throw new Exception("Subject not found");
            }
            StatisticGroup newGradeTable = new StatisticGroup()
            {
                Threshold = -1,
                ValueList = value_list,
                SubjectId = subjectId
            };
            newGradeTable.SetType(GroupType.GRADETABLE);
            var insertedGradeTable = await supabaseClient.From<StatisticGroup>().Insert(newGradeTable);
            return await querryService.GetFullStatisticGroup(insertedGradeTable.Models.First().Id);
        }

        public async Task<Requirement> CreateRequirement(Guid subjectId, RequirementType type, string name, float maxScore = -1, float score = -1)
        {
            Subject? existingSubject = dsService.GetAllSubjects().Find(s => s.Id == subjectId);
            if (existingSubject == null)
            {
                throw new Exception("Subject not found");
            }
            existingSubject.Requirements ??= new List<Requirement>();
            if (existingSubject.Requirements.Any(r => r.Name == name))
            {
                throw new Exception("Requirement with this name already exists in the subject");
            }
            Requirement newRequirement = new Requirement()
            {
                Id = Guid.CreateVersion7(),
                Name = name,
                MaxScore = maxScore,
                Result = score,
                SubjectId = subjectId
            };
            newRequirement.SetType(type);
            await supabaseClient.From<Requirement>().Insert(newRequirement);
            dsService.AddRequirementToSubject(subjectId, newRequirement);
            return await querryService.GetFullRequirement(newRequirement.Id);
        }

        public async Task<StatisticGroup> CreateStatisticGroup(Guid subjectId, GroupType type, float threshold)
        {
            var subjectRes = await supabaseClient
                .From<Subject>()
                .Where(s => s.Id == subjectId)
                .Get();
            Subject? existingSubject = subjectRes.Models.FirstOrDefault();
            existingSubject.Requirements ??= new List<Requirement>();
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
                Id = Guid.CreateVersion7(),
                Threshold = threshold,
                ValueList = new List<float>(),
                SubjectId = subjectId
                
            };
            newStatisticGroup.SetType(type);
            var insertedStatisticGroup = await supabaseClient.From<StatisticGroup>().Insert(newStatisticGroup);
            return await querryService.GetFullStatisticGroup(insertedStatisticGroup.Models.First().Id);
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
