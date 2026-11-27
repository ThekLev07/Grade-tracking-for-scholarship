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
        private readonly ToastService toastService;
        public RequirementService(Client supabaseClient, IQuerryService querryService, DataStorageService dsService, ToastService toastService)
        {
            this.supabaseClient = supabaseClient;
            this.querryService = querryService;
            this.dsService = dsService;
            this.toastService = toastService;
        }

        public async Task<Subject> AddRequirementToGroup(Guid groupId, Guid requirementId)
        {
            StatisticGroup? existingGroup = dsService.GetAllStatisticGroups().Find(g => g.Id == groupId);
            if (existingGroup == null)
            {
                throw new Exception("Statistic group not found");
            }
            Requirement? existingRequirement = dsService.GetAllRequirements().Find(r => r.Id == requirementId);
            if (existingRequirement == null)
            {
                throw new Exception("Requirement not found");
            }
            if (existingRequirement.StatisticGroupLinks?.Any(link => link.StatisticGroupId == groupId) == true)
            {
                return await querryService.GetFullSubject(existingRequirement.SubjectId); //Already linked
            }
            var link = new RequirementStatisticGroup
            {
                RequirementId = requirementId,
                StatisticGroupId = groupId
            };
            await supabaseClient.From<RequirementStatisticGroup>().Insert(link);
            dsService.AddRequirementToGroup(link.StatisticGroupId, link.RequirementId);
            return await querryService.GetFullSubject(existingRequirement.SubjectId);
        }

        public async Task<Requirement> AddScoreToRequirement(Guid reqId, float newScore, bool prediction = false)
        {
            Requirement? existingRequirement = dsService.GetAllRequirements().Find(r => r.Id == reqId);
            if (existingRequirement == null)
            {
                throw new Exception("Requirement not found");
            }
            if (newScore > existingRequirement.MaxScore)
            {
                throw new Exception($"New score must be smaller or equal to max score: {existingRequirement.MaxScore}");
            }
            Requirement updated = dsService.AddScoreToRequirement(reqId, newScore, prediction);
            toastService.ShowSuccess("Score updated");
            var res = await supabaseClient
                .From<Requirement>()
                .Where(r => r.Id == updated.Id)
                .Update(updated);
            return updated;
        }

        public async Task<StatisticGroup> CreateGradeTable(Guid subjectId, List<float> value_list)
        {
            Subject? existingSubject = dsService.GetAllSubjects().Find(s => s.Id == subjectId);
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
            await supabaseClient.From<StatisticGroup>().Insert(newGradeTable);
            dsService.AddStatisticGroupToSubject(subjectId,newGradeTable);
            return newGradeTable;
        }

        public async Task<Requirement> AddRequirementToSubject(Guid subjectId, RequirementType type, string name, float maxScore = -1, float score = -1)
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
            Subject? existingSubject = dsService.GetAllSubjects().Find(s => s.Id == subjectId);
            if (existingSubject == null)
            {
                throw new Exception("Subject not found");
            }
            existingSubject.Requirements ??= new List<Requirement>();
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
            dsService.AddStatisticGroupToSubject(subjectId, newStatisticGroup);
            return await querryService.GetFullStatisticGroup(insertedStatisticGroup.Models.First().Id);
        }

        public async Task<StatisticGroup> ModifyGradeTable(Guid subjectId, List<float> value_list)
        {
            Subject? existingSubject = dsService.GetAllSubjects().Find(s => s.Id == subjectId);
            if (existingSubject == null)
            {
                throw new Exception("Subject not found");
            }
            if (existingSubject.GradeTable == null)
            {
                throw new Exception("Grade table not found");
            }
            StatisticGroup existingGradeTable = existingSubject.GradeTable;
            existingGradeTable.ValueList = value_list;
            await supabaseClient
                .From<StatisticGroup>()
                .Where(g => g.Id == existingGradeTable.Id)
                .Update(existingGradeTable);
            dsService.UpdateGradeTableInSubject(subjectId, existingGradeTable);
            return existingGradeTable;
        }

        public async Task<Requirement> ModifyRequirement(Guid requirementId, RequirementType? type, string name = "", float maxScore = -1, float score = -1)
        {
            Requirement? existingRequirement = dsService.GetAllRequirements().Find(r => r.Id == requirementId);
            if (existingRequirement == null)
            {
                throw new Exception("Requirement not found");
            }
            if (!string.IsNullOrEmpty(name))
            {
                existingRequirement.Name = name;
            }
            if (maxScore >= 0)
            {
                existingRequirement.MaxScore = maxScore;
            }
            if (score >= 0)
            {
                existingRequirement.Result = score;
            }
            if (type != null)
            {
                existingRequirement.SetType(type.Value);
            }
            await supabaseClient
                .From<Requirement>()
                .Where(r => r.Id == requirementId)
                .Update(existingRequirement);
            dsService.UpdateRequirementInSubject(existingRequirement.SubjectId, existingRequirement);
            return await querryService.GetFullRequirement(existingRequirement.Id);
        }

        public async Task<StatisticGroup> ModifyStatisticGroup(Guid groupId, GroupType? type = null, float? threshold = -1)
        {
            StatisticGroup? existingGroup = dsService.GetAllStatisticGroups().Find(g => g.Id == groupId);
            if (existingGroup == null)
            {
                throw new Exception("Statistic group not found");
            }

            if (type != null)
            {
                existingGroup.SetType(type.Value);
            }

            if (threshold != null)
            {
                existingGroup.Threshold = threshold.Value;
            }
            await supabaseClient
                .From<StatisticGroup>()
                .Where(g => g.Id == groupId)
                .Update(existingGroup);
            dsService.UpdateStatisticGroupInSubject(existingGroup.SubjectId, existingGroup);
            return await querryService.GetFullStatisticGroup(existingGroup.Id);
        }

        public async Task<StatisticGroup> RemoveGradeTableFromSubject(Guid subjectId, Guid gradeTableId)
        {
            Subject? existingSubject = dsService.GetAllSubjects().Find(s => s.Id == subjectId);
            if (existingSubject == null)
            {
                throw new Exception("Subject not found");
            }
            StatisticGroup? existingGroup = dsService.GetAllStatisticGroups().Find(g => g.Id == gradeTableId);
            if (existingGroup == null)
            {
                throw new Exception("Statistic group not found");
            }
            if(existingGroup.SubjectId != existingSubject.Id)
            {
                throw new Exception("Grade Table not in subject");
            }
            var res = await supabaseClient.From<StatisticGroup>().Where(g => g.Id == gradeTableId).Delete();
            dsService.RemoveStatisticGroupFromSubject(subjectId,gradeTableId);
            return res.Model;
        }

        public async Task<Subject> RemoveRequirementFromGroup(Guid groupId, Guid requirementId)
        {
            StatisticGroup? existingGroup = dsService.GetAllStatisticGroups().Find(g => g.Id == groupId);
            if (existingGroup == null)
            {
                throw new Exception("Statistic group not found");
            }
            Requirement? existingRequirement = dsService.GetAllRequirements().Find(r => r.Id == requirementId);
            if (existingRequirement == null)
            {
                throw new Exception("Requirement not found");
            }
            if (existingRequirement.StatisticGroupLinks?.Any(link => link.StatisticGroupId == groupId) != true)
            {
                var link = new RequirementStatisticGroup
                {
                    RequirementId = requirementId,
                    StatisticGroupId = groupId
                };
                var res = await supabaseClient.From<RequirementStatisticGroup>().Delete(link);
                dsService.RemoveRequirementFromGroup(link.StatisticGroupId, link.RequirementId);
                return await querryService.GetFullSubject(existingRequirement.SubjectId);
            }
            else
            {
                throw new Exception("Requirement is not linked to the specified statistic group");
            }
        }

        public async Task<Subject> RemoveRequirementFromSubject(Guid semesterId, Guid requirementId)
        {
            Requirement? existingRequirement = dsService.GetAllRequirements().Find(r => r.Id == requirementId);
            if (existingRequirement == null)
            {
                throw new Exception("Requirement not found");
            }
            var res = await supabaseClient
                .From<Requirement>()
                .Where(r => r.Id == requirementId)
                .Delete();
            dsService.RemoveRequirementFromSubject(existingRequirement.SubjectId, requirementId);
            return await querryService.GetFullSubject(existingRequirement.SubjectId);
        }

        public async Task<StatisticGroup> RemoveStatisticGroupFromSubject(Guid subjectId, Guid groupId)
        {
            StatisticGroup? existingGroup = dsService.GetAllStatisticGroups().Find(g => g.Id == groupId);
            if (existingGroup == null)
            {
                throw new Exception("Statistic group not found");
            }
            var res = await supabaseClient
                .From<StatisticGroup>()
                .Where(g => g.Id == groupId)
                .Delete();
            dsService.RemoveStatisticGroupFromSubject(subjectId, groupId);
            return existingGroup;
        }
    }
}
