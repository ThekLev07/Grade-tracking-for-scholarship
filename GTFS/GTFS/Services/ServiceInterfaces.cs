
using Grade_tracking_for_scholarship.Models.Tables;
using Supabase.Gotrue;

namespace Grade_tracking_for_scholarship.Services
{
    public interface IAuthService
    {
        Task<Session?> RegisterAsync(string email, string password, string username);
        Task<Session?> LoginAsync(string email, string password);
        Task LogoutAsync();
        Task<bool> IsPremiumUser();
    }

    //public interface ITemplateService
    //{
    //    public IReadOnlyList<ProgramTemplate> GetPrograms();
    //    public IReadOnlyList<SemesterTemplate> GetSemesters(Guid programId);
    //    public IReadOnlyList<SubjectTemplate> GetSubjects(Guid semesterId);
    //    public IReadOnlyList<RequirementTemplate> GetRequirements(Guid subjectId);
    //    public IReadOnlyList<RequirementGroup> GetRequirementGroups(Guid subjectId);  
    //    public GradeTable GetGradeTable(Guid subjectId);
    //    public Guid UseProgramTemplate(Guid programId, params Guid[] semesterIds);
    //    public Guid UseSubjectTemplate(Guid semesterId, Guid subjectId);
    //    public Guid UseRequirementGroupTemplate(Guid subjectId, Guid requirementGroupId);
    //}

    public interface IProgramService
    {
        public Task<List<UniversityProgram>> GetProgramsForUser(Guid userId);
        public Task<UniversityProgram> CreateProgram(string name, Guid userId);
        public Task<UniversityProgram> ModifyProgram(Guid programId, string newName);
        public Task<bool> DeleteProgram(Guid programId);
    }

    public interface ISemesterService
    {
        public Task<Semester> CreateSemester(Guid programId, int number = -1);
        public Task<Semester> ModifySemester(Guid programId, Guid semesterId, int newNumber);
        public Task<UniversityProgram> AddSemesterToProgram(Guid programId, Guid semesterId);
        public Task<UniversityProgram> RemoveSemesterFromProgram(Guid programId, Guid semesterId);

        //public Task<IReadOnlyList<Subject>> GetSubjects(Semester semester);
    }
    public interface ISubjectService
    {
        public Task<Subject> CreateSubject(Guid semesterId, string name, int creditCount);
        public Task<Subject> ModifySubject(Guid subjectId, string newName = "", int newCreditCount = -1);
        public Task<Semester> AddSubjectToSemester(Guid semesterId, Guid subjectId);
        public Task<Semester> RemoveSubjectFromSemester(Guid semesterId, Guid subjectId);
        public Task<bool> CheckSatisfaction(Guid subjectId);
        public Task<Subject> ToggleCompletion(Guid subjectId);
        public Task<bool> DeleteSubject(Guid subjectId, Guid semesterId);

        //bool AddRequirements(Guid subjectId, params Guid[] requirementIds);
        //bool AddRequirementGroups(Guid subjectId, params Guid[] requirementGroupIds);
        //bool AddGradeTable(Guid subjectId, Guid gradeTableId);
        //public IReadOnlyList<Requirement> GetRequirements(Guid subjectId);
        //public IReadOnlyList<RequirementGroup> GetRequirementGroups(Guid subjectId);
        //public GradeTable GetGradeTable(Guid subjectId);
    }

    public interface IRequirementService
    {
        public Task<Requirement> CreateRequirement(Guid subjectId, RequirementType type, string name, float maxScore = -1, float score = -1);
        public Task<Requirement> ModifyRequirement(Guid requirementId, RequirementType? type, string name = "", float maxScore = -1, float score = -1);
        public Task<Subject> RemoveRequirementFromSubject(Guid subjectId, Guid requirementId);
        public Task<StatisticGroup> CreateStatisticGroup(Guid subjectId, GroupType type, float threshold);
        public Task<StatisticGroup> ModifyStatisticGroup(Guid groupId, GroupType? type = null, float? threshold = -1);
        public Task<StatisticGroup> RemoveStatisticGroupFromSubject(Guid subjectId, Guid groupId);
        public Task<StatisticGroup> CreateGradeTable(Guid subjectId, List<float> value_list);
        public Task<StatisticGroup> ModifyGradeTable(Guid subjectId, List<float> value_list);
        public Task<StatisticGroup> RemoveGradeTableFromSubject(Guid subjectId, Guid gradeTableId);
        public Task<Subject> AddRequirementToGroup(Guid groupId, Guid requirementId);
        public Task<Subject> RemoveRequirementFromGroup(Guid groupId, Guid requirementId);
        public Task<Requirement> AddScoreToRequirement(Guid reqId, float newScore, bool prediction = false);
    }

    public interface IQuerryService
    {
        public Task<List<UniversityProgram>> GetFullProgramsForUser(Guid userId) ;
        public Task<UniversityProgram> GetFullProgram(Guid programId);
        public Task<Semester> GetFullSemester(Guid semesterId);
        public Task<Subject> GetFullSubject(Guid subjectId);
        public Task<Requirement> GetFullRequirement(Guid requirementId);
        public Task<StatisticGroup> GetFullStatisticGroup(Guid groupId);
    }

}
