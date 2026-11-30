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
                toastService.ShowSuccess($"Subject added to semester successfully.");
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
                toastService.ShowError($"Error toggling subject completion: {ex.Message}");
            }
        }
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
                    clonedSubject.StatisticGroups ??= new List<StatisticGroup>();
                    StatisticGroup? gradeTable = clonedSubject.StatisticGroups.Find(s => s.GetType() == GroupType.GRADETABLE);
                    if (gradeTable != null)
                    {
                        clonedSubject.StatisticGroups.Remove(gradeTable);
                        clonedSubject.GradeTable = gradeTable;
                    }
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
