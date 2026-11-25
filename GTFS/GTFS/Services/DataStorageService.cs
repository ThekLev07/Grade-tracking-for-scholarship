using Grade_tracking_for_scholarship.Models;
using Grade_tracking_for_scholarship.Models.Tables;
using MyMauiApp;
using Supabase;
using System.Diagnostics;

namespace Grade_tracking_for_scholarship.Services
{
    public class DataStorageService
    {
        private Supabase.Client supabaseClient;
        public event Action? OnStateChanged;
        public List<UniversityProgram> Programs { get; private set; } = new();
        private List<UniversityProgram> TemplatePrograms { get; set; } = new();
        public DateTime TemlateUpdateTime { get; private set; } = DateTime.MinValue;

        public DataStorageService(Supabase.Client supabase)
        {
            AsyncCtor(supabase);
        }
        async Task AsyncCtor(Supabase.Client supabase)
        {
            if (supabase is null)
            {
                var options = new SupabaseOptions
                {
                    AutoRefreshToken = true,
                    AutoConnectRealtime = true,
                    SessionHandler = new SessionPersistence()
                };

                supabase = new Supabase.Client(SupabaseSecrets.Url, SupabaseSecrets.AnonKey, options);
                await supabase.InitializeAsync();
            }
            supabaseClient = supabase;
            if (supabaseClient.Auth.CurrentUser?.Id != null)
            {
                Guid userId;
                Parser.TryParseGuid(supabaseClient.Auth.CurrentUser?.Id!, "", out userId);
                System.Diagnostics.Debug.WriteLine(userId);
                await LoadProgramsAsync(userId);
                await LoadTemplateProgramsAsync(userId);
            }
        }
        public async Task LoadProgramsAsync(Guid userId)
        {
            string currentUserId = supabaseClient.Auth.CurrentUser!.Id!;
            var res = await supabaseClient
                .From<UniversityProgram>()
                .SelectDeep()
                .Where(p => p.UserId == userId)
                .Get();
            Programs = res.Models.ToList();
            CleanData(Programs);
            NotifyStateChanged();
        }

        public async Task LoadTemplateProgramsAsync(Guid userId)
        {
            string currentUserId = supabaseClient.Auth.CurrentUser!.Id!;
            var res = await supabaseClient
                .From<UniversityProgram>()
                .Select("*,semester(*,subject:subject_templates(*,requirement:requirement_templates(*),statistic_group(*,requirement_statistic_group(*))))")
                .Where(p => p.UserId != userId)
                .Get();

            TemplatePrograms = res.Models.ToList();
            CleanData(TemplatePrograms);
            TemlateUpdateTime = DateTime.Now;
            NotifyStateChanged();
        }

        public async Task<List<UniversityProgram>> GetTemplatePrograms()
        {
            if (TemplatePrograms == null || (DateTime.Now - TemlateUpdateTime).TotalMinutes > 5)
            {
                await LoadTemplateProgramsAsync(Guid.Parse(supabaseClient.Auth.CurrentUser!.Id!));
            }
            return TemplatePrograms ?? new List<UniversityProgram>();
        }

        public async Task<List<Semester>> GetTemplateSemesters()
        {
            await GetTemplatePrograms();
            List<Semester> res = new();
            foreach (UniversityProgram p in TemplatePrograms)
            {
                if (p.Semesters != null && p.Semesters.Count() > 0)
                {
                    foreach (Semester s in p.Semesters)
                    {
                        s.ProgramName = p.Name;
                    }
                    res.AddRange(p.Semesters);
                }
            }
            return res;
        }

        public async Task<List<Subject>> GetTemplateSubjects()
        {
            await GetTemplatePrograms();
            List<Subject> res = new();
            foreach (UniversityProgram p in TemplatePrograms)
            {
                if (p.Semesters != null && p.Semesters.Count() > 0)
                {
                    foreach(Semester s in p.Semesters)
                    {
                        if (s.Subjects != null && s.Subjects.Count() > 0)
                        {
                            res.AddRange(s.Subjects);
                        }
                    }
                }
            }
            return res;
        }

        private void CleanData(List<UniversityProgram> programs)
        {
            foreach (UniversityProgram p in programs)
            {
                p.Semesters ??= new List<Semester>();
                foreach (Semester s in p.Semesters)
                {
                    s.Subjects ??= new List<Subject>();
                    foreach (Subject sub in s.Subjects)
                    {
                        sub.Requirements ??= new List<Requirement>();
                        sub.StatisticGroups ??= new List<StatisticGroup>();
                        StatisticGroup? gradeTable = sub.StatisticGroups.Find(stat => stat.GetType() == GroupType.GRADETABLE);
                        if (gradeTable is not null)
                        {
                            sub.StatisticGroups.Remove(gradeTable);
                            sub.GradeTable = gradeTable;
                        }
                    }
                }
            }
        }
        private void NotifyStateChanged() => OnStateChanged?.Invoke();
        public List<Semester> GetAllSemesters()
        {
            List<Semester> allSemesters = new List<Semester>();
            foreach (var program in Programs)
            {
                program.Semesters ??= new List<Semester>();

                allSemesters.AddRange(program.Semesters);
            }
            NotifyStateChanged();

            return allSemesters;
        }

        public List<Subject> GetAllSubjects()
        {
            List<Subject> allSubjects = new List<Subject>();
            foreach (var program in Programs)
            {
                program.Semesters ??= new List<Semester>();
                foreach (var semester in program.Semesters)
                {
                    semester.Subjects ??= new List<Subject>();
                    allSubjects.AddRange(semester.Subjects);
                }
            }
            NotifyStateChanged();
            return allSubjects;

        }

        public List<Requirement> GetAllRequirements()
        {
            List<Requirement> allRequirements = new List<Requirement>();
            foreach (var program in Programs)
            {
                program.Semesters ??= new List<Semester>();
                foreach (var semester in program.Semesters)
                {
                    semester.Subjects ??= new List<Subject>();
                    foreach (var subject in semester.Subjects)
                    {
                        subject.Requirements ??= new List<Requirement>();
                        allRequirements.AddRange(subject.Requirements);
                    }
                }
            }
            return allRequirements;
        }

        public List<StatisticGroup> GetAllStatisticGroups()
        {
            List<StatisticGroup> allStatisticGroups = new List<StatisticGroup>();
            foreach (var program in Programs)
            {
                program.Semesters ??= new List<Semester>();
                foreach (var semester in program.Semesters)
                {
                    semester.Subjects ??= new List<Subject>();
                    foreach (var subject in semester.Subjects)
                    {
                        subject.StatisticGroups ??= new List<StatisticGroup>();
                        allStatisticGroups.AddRange(subject.StatisticGroups);
                        if (subject.GradeTable != null) allStatisticGroups.Add(subject.GradeTable);
                    }
                }
            }
            return allStatisticGroups;
        }

        #region Program Management

        public void AddProgram(UniversityProgram program)
        {
            if (!Programs.Any(p => p.Id == program.Id))
            {
                Programs.Add(program);
                NotifyStateChanged();
            }
            else
            {
                throw new Exception("Local Storage Error: Program already exists");
            }
        }

        public void RemoveProgram(Guid programId)
        {
            UniversityProgram? programToRemove = Programs.FirstOrDefault(p => p.Id == programId);
            if (programToRemove != null)
            {
                Programs.Remove(programToRemove);
                NotifyStateChanged();
            }
            else
            {
                throw new Exception("Local Storage Error: Program not found");
            }
        }

        public void UpdateProgram(UniversityProgram updatedProgram)
        {
            int index = Programs.FindIndex(p => p.Id == updatedProgram.Id);
            if (index != -1)
            {
                Programs[index] = updatedProgram;
                NotifyStateChanged();
            }
            else
            {
                throw new Exception("Local Storage Error: Program not found");
            }
        }
        #endregion

        #region Semester Management

        public void AddSemesterToProgram(Guid programId, Semester semester)
        {
            UniversityProgram? program = Programs.FirstOrDefault(p => p.Id == programId);
            if (program != null)
            {
                program.Semesters ??= new List<Semester>();
                if (!program.HasSemesterWithId(semester.Id))
                {
                    program.Semesters.Add(semester);
                    NotifyStateChanged();
                }
                else
                {
                    throw new Exception("Local Storage Error: Semester already exists in the program");
                }
            }
            else
            {
                throw new Exception("Local Storage Error: Program not found");
            }
        }

        public void RemoveSemesterFromProgram(Guid programId, Guid semesterId)
        {
            UniversityProgram? program = Programs.FirstOrDefault(p => p.Id == programId);
            if (program != null)
            {
                Semester? semesterToRemove = program.Semesters?.FirstOrDefault(s => s.Id == semesterId);
                if (semesterToRemove != null)
                {
                    program.Semesters?.Remove(semesterToRemove);
                    NotifyStateChanged();
                }
                else
                {
                    throw new Exception("Local Storage Error: Semester not found in the program");
                }
            }
            else
            {
                throw new Exception("Local Storage Error: Program not found");
            }
        }

        public void UpdateSemester(Semester updatedSemester)
        {
            UniversityProgram? program = Programs.FirstOrDefault(p => p.Id == updatedSemester.ProgramId);
            if (program != null)
            {
                int index = program.Semesters?.FindIndex(s => s.Id == updatedSemester.Id) ?? -1;
                if (index != -1)
                {
                    program.Semesters![index] = updatedSemester;
                    NotifyStateChanged();
                }
                else
                {
                    throw new Exception("Local Storage Error: Semester not found in the program");
                }
            }
            else
            {
                throw new Exception("Local Storage Error: Program not found");
            }
        }

        #endregion

        #region Subject Management


        public void AddSubjectToSemester(Guid semesterId, Subject subject)
        {
            Semester? semester = GetAllSemesters().FirstOrDefault(s => s.Id == semesterId);
            if (semester != null)
            {
                semester.Subjects ??= new List<Subject>();
                semester.Subjects.Add(subject);
                NotifyStateChanged();
            }
            else
            {
                throw new Exception("Local Storage Error: Semester not found");
            }
        }

        public void RemoveSubjectFromSemester(Guid semesterId, Guid subjectId)
        {
            Semester? semester = GetAllSemesters().FirstOrDefault(s => s.Id == semesterId);
            if (semester != null)
            {
                Subject? subjectToRemove = semester.Subjects?.FirstOrDefault(s => s.Id == subjectId);
                if (subjectToRemove != null)
                {
                    semester.Subjects?.Remove(subjectToRemove);
                    NotifyStateChanged();
                }
                else
                {
                    throw new Exception("Local Storage Error: Subject not found in the semester");
                }
            }
            else
            {
                throw new Exception("Local Storage Error: Semester not found");
            }
        }

        public void UpdateSubjectInSemester(Guid semesterId, Subject updatedSubject)
        {
            Semester? semester = GetAllSemesters().FirstOrDefault(s => s.Id == semesterId);
            if (semester != null)
            {
                int index = semester.Subjects?.FindIndex(s => s.Id == updatedSubject.Id) ?? -1;
                if (index != -1)
                {
                    semester.Subjects![index] = updatedSubject;
                    NotifyStateChanged();
                }
                else
                {
                    throw new Exception("Local Storage Error: Subject not found in the semester");
                }
            }
            else
            {
                throw new Exception("Local Storage Error: Semester not found");
            }
        }
        #endregion

        #region Requirement Management

        public Requirement AddScoreToRequirement(Guid reqId, float newScore, bool prediction)
        {
            Requirement? requirement = GetAllRequirements().FirstOrDefault(r => r.Id == reqId);
            if (requirement == null)
            {
                throw new Exception("Local Storage Error: Requirement not found in the subject");
            }
            if (prediction)
            {
                requirement.PredictedResult = newScore;
            }
            else
            {
                requirement.Result = newScore;
            }
            NotifyStateChanged();
            return requirement;
        }
        public void AddRequirementToSubject(Guid subjectId, Requirement requirement)
        {
            Subject? subject = GetAllSubjects().FirstOrDefault(s => s.Id == subjectId);
            if (subject != null)
            {
                subject.Requirements ??= new List<Requirement>();
                subject.Requirements.Add(requirement);
                NotifyStateChanged();
            }
            else
            {
                throw new Exception("Local Storage Error: Subject not found");
            }
        }

        public void RemoveRequirementFromSubject(Guid subjectId, Guid requirementId)
        {
            Subject? subject = GetAllSubjects().FirstOrDefault(s => s.Id == subjectId);
            if (subject != null)
            {
                Requirement? requirementToRemove = subject.Requirements?.FirstOrDefault(r => r.Id == requirementId);
                if (requirementToRemove != null)
                {
                    subject.Requirements?.Remove(requirementToRemove);
                    NotifyStateChanged();
                }
                else
                {
                    throw new Exception("Local Storage Error: Requirement not found in the subject");
                }
            }
            else
            {
                throw new Exception("Local Storage Error: Subject not found");
            }
        }

        public void UpdateRequirementInSubject(Guid subjectId, Requirement updatedRequirement)
        {
            Subject? subject = GetAllSubjects().FirstOrDefault(s => s.Id == subjectId);
            if (subject != null)
            {
                int index = subject.Requirements?.FindIndex(r => r.Id == updatedRequirement.Id) ?? -1;
                if (index != -1)
                {
                    subject.Requirements![index] = updatedRequirement;
                    NotifyStateChanged();
                }
                else
                {
                    throw new Exception("Local Storage Error: Requirement not found in the subject");
                }
            }
            else
            {
                throw new Exception("Local Storage Error: Subject not found");
            }
        }
        #endregion

        #region StatisticGroup Management

        public void AddStatisticGroupToSubject(Guid subjectId, StatisticGroup group)
        {
            Subject? subject = GetAllSubjects().FirstOrDefault(s => s.Id == subjectId);
            if (subject != null)
            {
                if (group.GetType() == GroupType.GRADETABLE)
                {
                    if (subject.GradeTable != null && subject.GradeTable.ValueList.Count > 0)
                    {
                        throw new Exception("Local Storage Error: Subject already has Grade Table");
                    }
                    subject.GradeTable = group;
                    NotifyStateChanged();
                }
                else
                {
                    subject.StatisticGroups ??= new List<StatisticGroup>();
                    subject.StatisticGroups.Add(group);
                    NotifyStateChanged();
                }
            }
            else
            {
                throw new Exception("Local Storage Error: Subject not found");
            }
        }

        public void RemoveStatisticGroupFromSubject(Guid subjectId, Guid groupId)
        {
            Subject? subject = GetAllSubjects().FirstOrDefault(s => s.Id == subjectId);
            if (subject == null)
            {
                throw new Exception("Local Storage Error: Subject not found");
            }

            StatisticGroup? groupToRemove = subject.StatisticGroups?.FirstOrDefault(g => g.Id == groupId);
            if (groupToRemove == null)
            {
                groupToRemove = subject.GradeTable?.Id == groupId ? subject.GradeTable : null;
            }

            if (groupToRemove == null)
            {
                throw new Exception("Local Storage Error: Statistic group not found in the subject");
            }

            if (groupToRemove.GetType() == GroupType.GRADETABLE)
            {
                if (subject.GradeTable != null && subject.GradeTable.Id == groupToRemove.Id)
                {
                    subject.GradeTable = null;
                    NotifyStateChanged();
                }
                if (subject.GradeTable == null || subject.GradeTable.Id != groupToRemove.Id)
                {
                    throw new Exception("Local Storage Error: Grade Table not found in the subject");
                }
            }
            else
            {
                subject.StatisticGroups?.Remove(groupToRemove);
                NotifyStateChanged();
            }
        }

        public void UpdateStatisticGroupInSubject(Guid subjectId, StatisticGroup updatedGroup)
        {
            Subject? subject = GetAllSubjects().FirstOrDefault(s => s.Id == subjectId);
            if (subject != null)
            {
                int index = subject.StatisticGroups?.FindIndex(g => g.Id == updatedGroup.Id) ?? -1;
                if (index != -1)
                {
                    subject.StatisticGroups![index] = updatedGroup;
                    NotifyStateChanged();
                }
                else
                {
                    throw new Exception("Local Storage Error: Statistic group not found in the subject");
                }
            }
            else
            {
                throw new Exception("Local Storage Error: Subject not found");
            }
        }

        public void UpdateGradeTableInSubject(Guid subjectId, StatisticGroup updatedGradeTable)
        {
            Subject? subject = GetAllSubjects().FirstOrDefault(s => s.Id == subjectId);
            if (subject != null)
            {
                if (subject.GradeTable != null && subject.GradeTable.Id == updatedGradeTable.Id)
                {
                    subject.GradeTable = updatedGradeTable;
                    NotifyStateChanged();
                }
                else if (subject.GradeTable == null || subject.GradeTable.Id != updatedGradeTable.Id)
                {
                    throw new Exception("Local Storage Error: Grade Table not found in the subject");
                }
                else
                {
                    throw new Exception("Local Storage Error: Grade Table not found in the subject");
                }
            }
            else
            {
                throw new Exception("Local Storage Error: Subject not found");
            }
        }

        #endregion

        #region Link Management

        public void AddRequirementToGroup(Guid groupId, Guid requirementId)
        {
            StatisticGroup? group = GetAllStatisticGroups().FirstOrDefault(g => g.Id == groupId);
            if (group != null)
            {
                Requirement? requirement = GetAllRequirements().FirstOrDefault(r => r.Id == requirementId);
                if (requirement != null)
                {
                    var link = group.RequirementLinks?.FirstOrDefault(l => l.RequirementId == requirementId && l.StatisticGroupId == groupId);
                    if (link == null)
                    {
                        group.RequirementLinks?.Add(new RequirementStatisticGroup
                        {
                            RequirementId = requirementId,
                            StatisticGroupId = groupId
                        });
                        NotifyStateChanged();
                    }
                    else
                    {
                        throw new Exception("Local Storage Error: Link already exists");
                    }
                }
                else
                {
                    throw new Exception("Local Storage Error: Requirement not found");
                }
            }
            else
            {
                throw new Exception("Local Storage Error: Statistic group not found");
            }
        }

        public void RemoveRequirementFromGroup(Guid groupId, Guid requirementId)
        {
            StatisticGroup? group = GetAllStatisticGroups().FirstOrDefault(g => g.Id == groupId);
            if (group != null)
            {
                Requirement? requirement = GetAllRequirements().FirstOrDefault(r => r.Id == requirementId);
                if (requirement != null)
                {
                    var link = group.RequirementLinks?.FirstOrDefault(l => l.RequirementId == requirementId && l.StatisticGroupId == groupId);
                    if (link != null)
                    {
                        group.RequirementLinks?.Remove(link);
                        NotifyStateChanged();
                    }
                    else
                    {
                        throw new Exception("Local Storage Error: Link not found");
                    }
                }
                else
                {
                    throw new Exception("Local Storage Error: Requirement not found");
                }
            }
            else
            {
                throw new Exception("Local Storage Error: Statistic group not found");
            }
        }

        #endregion

    }

    public enum TemplateType
    {
        SEMESTER,
        SUBJECT
    }
}
