using Grade_tracking_for_scholarship.Models;

namespace Grade_tracking_for_scholarship.Services
{
    public class SemesterService : ISemesterService
    {
        public Guid AddSubjectToSemester(Guid semesterId, Guid subjectId)
        {
            throw new NotImplementedException();
        }

        public Guid CreateSemester(Guid programId, int number = -1)
        {
            throw new NotImplementedException();
        }

        public IReadOnlyList<Models.Tables.Subject> GetSubjects(Guid semesterId)
        {
            throw new NotImplementedException();
        }
    }
}
