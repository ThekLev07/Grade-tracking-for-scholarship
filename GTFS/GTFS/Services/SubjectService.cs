using Grade_tracking_for_scholarship.Components.Pages;
using Grade_tracking_for_scholarship.Models.Tables;
using MyMauiApp;
using Supabase;

namespace Grade_tracking_for_scholarship.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly Client supabaseClient;
        private readonly IQuerryService querryService;
        private readonly DataStorageService dsService;
        private readonly ToastService toastService;

        public SubjectService(Client supabaseClient, IQuerryService querryService, DataStorageService dsService, ToastService toastService)
        {
            this.supabaseClient = supabaseClient;
            this.querryService = querryService;
            this.dsService = dsService;
            this.toastService = toastService;
        }

        //public async Task<bool> CheckSatisfaction(Guid subjectId)
        //{
        //    var subjectRes = await supabaseClient
        //        .From<Subject>()
        //        .Select("*, statistic_group(*, requirement_statistic_group(*, requirement(*)))")
        //        .Where(s => s.Id == subjectId)
        //        .Get();
        //    Subject? existingSubject = subjectRes.Models.FirstOrDefault();
        //    if (existingSubject == null)
        //    {
        //        throw new Exception("Subject not found");
        //    }
        //    if (existingSubject.StatisticGroups == null || existingSubject.StatisticGroups.Count == 0)
        //    {
        //        return true;
        //    }
        //    bool canSatisfy = true;
        //    foreach (var reqGroup in existingSubject.StatisticGroups)
        //    {
        //        bool sumGroup = reqGroup.GetType() == GroupType.SUM;
        //        float goal = reqGroup.Threshold;
        //        float acc = 0;

        //        var linkedRequirementIds = reqGroup.RequirementLinks.Select(link => link.RequirementId).ToList();
        //        var requirementsInGroup = existingSubject.Requirements
        //                                         .Where(req => linkedRequirementIds.Contains(req.Id))
        //                                         .ToList();
        //        foreach (var link in reqGroup.RequirementLinks)
        //        {
        //            Requirement? requirement = requirementsInGroup.Find(r => r.Id == link.RequirementId);
        //            if (requirement == null)
        //            {
        //                throw new Exception("Requirement not found for the statistic group");
        //            }
        //            if (sumGroup)
        //            {
        //                acc += requirement.Result;
        //            }
        //            else if (requirement.Result < goal)
        //            {
        //                return false;
        //            }

        //        }
        //        if (sumGroup && acc < goal)
        //        {
        //            return false;
        //        }
        //    }
        //    return canSatisfy;
        //}

        public async Task AddSubjectToSemester(Guid semesterId, string name, int creditCount)
        {
            try
            {
                Subject newSub = new Subject
                {
                    Id = Guid.CreateVersion7(),
                    Name = name,
                    Credit = creditCount,
                    SemesterId = semesterId
                };
                Semester? semester = dsService.GetAllSemesters().Find(s => s.Id == semesterId);
                if (semester == null)
                {
                    throw new Exception("Semester not found");
                }
                semester.Subjects ??= new List<Subject>();
                if (semester.Subjects.Any(s => s.Name == name))
                {
                    throw new Exception("Subject with this name already exists in the semester");
                }
                var res = await supabaseClient
                    .From<Subject>()
                    .Insert(newSub);
                dsService.AddSubjectToSemester(semesterId, res.Models.First());
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error creating subject: {ex.Message}");
            }
        }

        public async Task ModifySubject(Guid subjectId, string newName = "", int newCreditCount = -1)
        {
            try
            {
                Subject? existingSubject = dsService.GetAllSubjects().Find(s => s.Id == subjectId);
                if (existingSubject is null)
                {
                    throw new Exception("Subject not found");
                }
                if (!string.IsNullOrEmpty(newName))
                {
                    existingSubject.Name = newName;
                }
                if (newCreditCount != -1)
                {
                    existingSubject.Credit = newCreditCount;
                }

                await supabaseClient.From<Subject>().Where(s => s.Id == subjectId).Update(existingSubject);
                dsService.UpdateSubjectInSemester(existingSubject.SemesterId, existingSubject);
                toastService.ShowSuccess($"Subject modified successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error modifying subject: {ex.Message}");
            }
        }

        public async Task RemoveSubjectFromSemester(Guid semesterId, Guid subjectId)
        {
            try
            {
                Semester? existingSemester = dsService.GetAllSemesters().Find(s => s.Id == semesterId);
                if (existingSemester == null)
                {
                    throw new Exception("Semester not found");
                }
                Subject? existingSubject = dsService.GetAllSubjects().Find(s => s.Id == subjectId);
                if (existingSubject == null)
                {
                    throw new Exception("Subject not found");
                }
                if (existingSubject.SemesterId != semesterId)
                {
                    throw new Exception("Subject does not belong to the specified semester");
                }
                var res = await supabaseClient
                    .From<Subject>()
                    .Where(s => s.Id == subjectId)
                    .Delete();
                dsService.RemoveSubjectFromSemester(semesterId, subjectId);
                toastService.ShowSuccess($"Subject removed from semester successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error removing subject from semester: {ex.Message}");
            }
        }

        public async Task ToggleCompletion(Guid subjectId)
        {
            try
            {
                Subject? existingSubject = dsService.GetAllSubjects().Find(s => s.Id == subjectId);
                if (existingSubject == null)
                {
                    throw new Exception("Subject not found");
                }
                existingSubject.Completed = !existingSubject.Completed;
                await supabaseClient.From<Subject>().Where(s => s.Id == subjectId).Update(existingSubject);
                dsService.UpdateSubjectInSemester(existingSubject.SemesterId, existingSubject);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error toggling subject completion: {ex.Message}");
            }
        }
        //public async Task RemoveSubjectFromSemester(Guid subjectId, Guid semesterId)
        //{
        //    try
        //    {
        //        var res = await supabaseClient
        //            .From<Subject>()
        //            .Where(p => p.Id == subjectId)
        //            .Delete();

        //        if (res.Models.Count > 0)
        //        {
        //            dsService.RemoveSubjectFromSemester(semesterId, subjectId);
        //            toastService.ShowSuccess($"Subject deleted successfully.");
        //        }
        //        else
        //        {
        //            throw new Exception("Subject not found");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception($"Error deleting subject: {ex.Message}");
        //    }
        //}

        public async Task CloneSubjectTemplateAsync(Guid templateSubjectId, Guid targetSemesterId)
        {
            try
            {
                var rpcParams = new Dictionary<string, object>
                {
                    { "source_subject_id", templateSubjectId },
                    { "target_semester_id", targetSemesterId }
                };

                var newSubjectId = await supabaseClient.Rpc<Guid>("clone_subject_template", rpcParams);
                System.Diagnostics.Debug.WriteLine($"Cloned subject ID: {newSubjectId}");
                var clonedSubject = await supabaseClient
                    .From<Subject>()
                    .Select("*,requirement(*),statistic_group(*,requirement_statistic_group(*))")
                    .Where(s => s.Id == newSubjectId)
                    .Single();

                if (clonedSubject != null)
                {
                    dsService.AddSubjectToSemester(clonedSubject.SemesterId, clonedSubject);
                    toastService.ShowSuccess($"Subject cloned successfully.");
                }
                else
                {
                    throw new Exception("Failed to clone subject template.");
                }
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error cloning subject template: {ex.Message}");
            }
        }
    }
}
