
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
        public Task<UniversityProgram> CreateProgram(string name, Guid userId);
        public Task<UniversityProgram> ModifyProgram(Guid programId, string newName);
        public Task<UniversityProgram> GetProgram(Guid programId);
        public Task<bool> DeleteProgram(Guid programId);
    }

    public interface ISemesterService
    {
        public Task<Semester> CreateSemester(UniversityProgram program, int number = -1);
        public Task<UniversityProgram> AddSemesterToProgram(UniversityProgram program, Semester semester);
        public Task<Semester> RemoveSemesterFromProgram(UniversityProgram program, Semester semester);
        public Task<Semester> ModifySemester(Semester semester, int newNumber);

        //public Task<IReadOnlyList<Subject>> GetSubjects(Semester semester);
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
