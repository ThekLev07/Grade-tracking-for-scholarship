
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
        Task SetUserType(UserType userType);
    }

    public interface IProgramService
    {
        public Task<List<UniversityProgram>> GetProgramsForUser(Guid userId);
        public Task CreateProgram(string name, Guid userId);
        public Task ModifyProgram(Guid programId, string newName);
        public Task DeleteProgram(Guid programId);
    }

    public interface ISemesterService
    {
        public Task CloneSemesterTemplateAsync(Guid templateSemesterId, Guid targetProgramId, int? year = null, bool? fall = null);
        public Task AddSemesterToProgram(Guid programId, int number = -1);
        public Task ModifySemester(Guid programId, Guid semesterId, int newNumber);
        public Task RemoveSemesterFromProgram(Guid programId, Guid semesterId);
    }
    public interface ISubjectService
    {
        public Task CloneSubjectTemplateAsync(Guid templateSubjectId, Guid targetSemesterId);
        public Task AddSubjectToSemester(Guid semesterId, string name, int creditCount);
        public Task ModifySubject(Guid subjectId, string newName = "", int newCreditCount = -1);
        public Task ToggleCompletion(Guid subjectId);
        public Task RemoveSubjectFromSemester(Guid subjectId, Guid semesterId);
    }

    public interface IRequirementService
    {
        public Task<Requirement> AddRequirementToSubject(Guid subjectId, RequirementType type, string name, float maxScore = -1, float score = -1);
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
