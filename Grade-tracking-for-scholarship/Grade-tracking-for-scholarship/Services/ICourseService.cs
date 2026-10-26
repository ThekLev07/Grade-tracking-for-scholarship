using Grade_tracking_for_scholarship.Models;

namespace Grade_tracking_for_scholarship.Services
{
    public interface ICourseService
    {
        Semester CreateSemester(uint year, bool fall, ushort number);
        bool AddSubjectToSemester(Semester semester, Subject subject);
        IReadOnlyList<Subject> GetSubjects(Semester semester);
        Semester BuildDemoSemester();
    }
}
