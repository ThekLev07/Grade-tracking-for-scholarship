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

        public async Task AddRequirementToGroup(Guid groupId, Guid requirementId)
        {
            try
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
                    return; //Already linked
                }
                var link = new RequirementStatisticGroup
                {
                    RequirementId = requirementId,
                    StatisticGroupId = groupId
                };
                await supabaseClient.From<RequirementStatisticGroup>().Insert(link);
                dsService.AddRequirementToGroup(link.StatisticGroupId, link.RequirementId);
                toastService.ShowSuccess($"Requirement added to group successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error adding requirement to group: {ex.Message}");
            }
        }

        public async Task AddPredictionToRequirement(Guid reqId, float newScore, bool hideToast = false)
        {
            try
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
                Requirement updated = dsService.AddScoreToRequirement(reqId, newScore, true);
                if (!hideToast)
                {
                toastService.ShowSuccess("Score updated");

                }
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error adding score to requirement: {ex.Message}");
            }
        }

        public async Task CreateGradeTable(Guid subjectId, List<float> value_list)
        {
            try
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
                toastService.ShowSuccess($"Grade table created successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error creating grade table: {ex.Message}");
            }
        }

        public async Task AddRequirementToSubject(Guid subjectId, RequirementType type, string name, float maxScore = -1, float score = -1)
        {
            try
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
                toastService.ShowSuccess($"Requirement added to subject successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error adding requirement to subject: {ex.Message}");
            }
        }

        public async Task CreateStatisticGroup(Guid subjectId, GroupType type, float threshold)
        {
            try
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
                toastService.ShowSuccess($"Statistic group created successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error creating statistic group: {ex.Message}");
            }
        }

        public async Task ModifyGradeTable(Guid subjectId, List<float> value_list)
        {
            try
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
                toastService.ShowSuccess("Grade table modified successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError("Error modifying Grade table: " + ex.Message);
            }
        }

        public async Task ModifyRequirement(Guid requirementId, RequirementType? type, string name = "", float maxScore = -1, float score = -1)
        {
            try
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
                toastService.ShowSuccess("Requirement modified successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError("Error modifying requirement: " + ex.Message);
            }
        }

        public async Task ModifyStatisticGroup(Guid groupId, GroupType? type = null, float? threshold = -1)
        {
            try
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
                toastService.ShowSuccess("Statistic group modified successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError("Error modifying statistic group: " + ex.Message);
            }
        }

        public async Task RemoveGradeTableFromSubject(Guid subjectId, Guid gradeTableId)
        {
            try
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
                toastService.ShowSuccess("Grade table deleted successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError("Error deleting grade table: " + ex.Message);
            }
        }

        public async Task RemoveRequirementFromGroup(Guid groupId, Guid requirementId)
        {
            try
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
                    toastService.ShowSuccess("Requirement successfully removed from group.");
                }
                else
                {
                    throw new Exception("Requirement is not linked to the specified statistic group");
                }
            }
            catch (Exception ex)
            {
                toastService.ShowError("Error removing requirement from group: " + ex.Message);
            }
        }

        public async Task RemoveRequirementFromSubject(Guid semesterId, Guid requirementId)
        {
            try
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
                toastService.ShowSuccess("Requirement removed from subject successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError("Error removing requirement from subject: " + ex.Message);
            }
        }

        public async Task RemoveStatisticGroupFromSubject(Guid subjectId, Guid groupId)
        {
            try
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
                toastService.ShowSuccess("Group removed from subject successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError("Error removing group from subject: " + ex.Message);
            }
        }
    }
}
