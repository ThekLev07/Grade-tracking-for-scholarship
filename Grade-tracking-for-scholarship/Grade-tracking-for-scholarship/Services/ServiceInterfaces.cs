
using Grade_tracking_for_scholarship.Models.Tables;
using Supabase.Gotrue;
using System;
using System.Collections.Generic;
using System.Text;


namespace Grade_tracking_for_scholarship.Services
{
    public interface IAuthService
    {
        Task<Session?> RegisterAsync(string email, string password, string username);
        Task<Session?> LoginAsync(string email, string password);
        Task LogoutAsync();
    }

    public interface ITemplateService
    {
        public IReadOnlyList<ProgramTemplate> GetPrograms();
        public IReadOnlyList<SemesterTemplate> GetSemesters(Guid programId);
        public IReadOnlyList<SubjectTemplate> GetSubjects(Guid semesterId);
        public IReadOnlyList<RequirementTemplate> GetRequirements(Guid subjectId);
        public IReadOnlyList<RequirementGroup> GetRequirementGroups(Guid subjectId);  
        public GradeTable GetGradeTable(Guid subjectId);
        public Guid UseProgramTemplate(Guid programId, params Guid[] semesterIds);
        public Guid UseSubjectTemplate(Guid semesterId, Guid subjectId);
        public Guid UseRequirementGroupTemplate(Guid subjectId, Guid requirementGroupId);
    }

    public interface IProgramService
    {
        public Task<Guid> CreateProgram(string name, Guid userId);
        public void ModifyProgram(Guid programId, string newName);
        public Task<bool> DeleteProgram(Guid programId);
        public Task<IReadOnlyList<Semester>> GetSemesters(Guid programId);
    }

    public interface ISemesterService
    {
        Guid CreateSemester(Guid programId, int number = -1);
        Guid AddSubjectToSemester(Guid semesterId, Guid subjectId);
        IReadOnlyList<Subject> GetSubjects(Guid semesterId);
    }
    public interface ISubjectService
    {
        Guid CreateSubject(string name, int creditCount);
        bool AddRequirements(Guid subjectId, params Guid[] requirementIds);
        bool AddRequirementGroups(Guid subjectId, params Guid[] requirementGroupIds);
        bool AddGradeTable(Guid subjectId, Guid gradeTableId);
        bool CheckSatisfaction(Guid subjectId);
        public IReadOnlyList<Requirement> GetRequirements(Guid subjectId);
        public IReadOnlyList<RequirementGroup> GetRequirementGroups(Guid subjectId);
        public GradeTable GetGradeTable(Guid subjectId);
    }

    public interface IRequirementService
    {
        Guid CreateRequirement(RequirementType type, string name);
        bool ModifyRequirement(Guid requirementId, RequirementType? type, string? name, float? maxScore, float? score, bool? isCompleted);
        bool DeleteRequirement(Guid requirementId);
    }

}
