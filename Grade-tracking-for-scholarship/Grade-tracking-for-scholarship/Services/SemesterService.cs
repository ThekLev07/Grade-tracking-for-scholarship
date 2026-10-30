using Grade_tracking_for_scholarship.Models;

namespace Grade_tracking_for_scholarship.Services
{
    public class SemesterService : ISemesterService
    {
        private readonly ISubjectService _subjectService;

        public SemesterService(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        public Semester CreateSemester(uint year, bool fall, ushort number)
        {
            return new Semester(year, fall, number);
        }

        public bool AddSubjectToSemester(Semester semester, Subject subject)
        {
            return semester.AddNewSubject(subject);
        }

        public IReadOnlyList<Subject> GetSubjects(Semester semester)
        {
            return semester.Subjects;
        }

        public Semester BuildDemoSemester()
        {
            var semester = CreateSemester(2026, false, 1);
            var subject = _subjectService.CreateSubject("Math", 5);

            var requirements = _subjectService.BuildDefaultRequirements().ToArray();
            _subjectService.AddRequirements(subject, requirements);

            int[] examRequirementIds = [requirements[0].Id, requirements[1].Id, requirements[2].Id];
            _subjectService.AddRequirementGroups(
                subject,
                new SumRequirementGroup(90, examRequirementIds)
                //new IndividualRequirementGroup(20, examRequirementIds),
                //new IndividualRequirementGroup(45, requirements[3].Id)
                );

            _subjectService.AddScoreForRequirement(subject, requirements[0].Id, 15);
            AddSubjectToSemester(semester, subject);

            return semester;
        }
    }
}
