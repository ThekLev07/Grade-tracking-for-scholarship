using Supabase;
using Grade_tracking_for_scholarship.Models.Tables;

namespace Grade_tracking_for_scholarship.Services
{
    public class SubjectService : ISubjectService
    {
        private readonly Client supabaseClient;
        private readonly IQuerryService querryService;

        public SubjectService(Client supabaseClient, IQuerryService querryService)
        {
            this.supabaseClient = supabaseClient;
            this.querryService = querryService;
        }

        public async Task<Semester> AddSubjectToSemester(Guid semesterId, Guid subjectId)
        {
            var semesterRes = await supabaseClient
                .From<Semester>()
                .Where(s => s.Id == semesterId)
                .Get();
            Semester? existingSemester = semesterRes.Models.FirstOrDefault();
            if (existingSemester == null)
            {
                throw new Exception("Semester not found");
            }
            var subjectRes = await supabaseClient
                .From<Subject>()
                .Where(s => s.Id == subjectId)
                .Get();
            Subject? existingSubject = subjectRes.Models.FirstOrDefault();
            if (existingSubject == null)
            {
                throw new Exception("Subject not found");
            }
            if (existingSubject.SemesterId == semesterId)
            {
                return await querryService.GetFullSemester(existingSemester.Id); //Already linked
            }
            existingSubject.SemesterId = semesterId;
            await existingSubject.Update<Subject>();
            var updateRes = await supabaseClient
                .From<Semester>()
                .Where(s => s.Id == semesterId)
                .Get();
            return await querryService.GetFullSemester(updateRes.Models.First().Id);
        }

        public async Task<bool> CheckSatisfaction(Guid subjectId)
        {
            var subjectRes = await supabaseClient
                .From<Subject>()
                .Select("*, statistic_group(*, requirement_statistic_group(*, requirement(*)))")
                .Where(s => s.Id == subjectId)
                .Get();
            Subject? existingSubject = subjectRes.Models.FirstOrDefault();
            if (existingSubject == null)
            {
                throw new Exception("Subject not found");
            }
            if (existingSubject.StatisticGroups == null || existingSubject.StatisticGroups.Count == 0)
            {
                return true;
            }
            bool canSatisfy = true;
            foreach (var reqGroup in existingSubject.StatisticGroups)
            {
                bool sumGroup = reqGroup.GetType() == GroupType.SUM;
                float goal = reqGroup.Threshold;
                float acc = 0;

                var linkedRequirementIds = reqGroup.RequirementLinks.Select(link => link.RequirementId).ToList();
                var requirementsInGroup = existingSubject.Requirements
                                                 .Where(req => linkedRequirementIds.Contains(req.Id))
                                                 .ToList();
                foreach (var link in reqGroup.RequirementLinks)
                {
                    Requirement? requirement = requirementsInGroup.Find(r => r.Id == link.RequirementId);
                    if (requirement == null)
                    {
                        throw new Exception("Requirement not found for the statistic group");
                    }
                    if (sumGroup)
                    {
                        acc += requirement.Result;
                    }
                    else if (requirement.Result < goal)
                    {
                        return false;
                    }

                }
                if (sumGroup && acc < goal)
                {
                    return false;
                }
            }
            return canSatisfy;
        }

        public async Task<Subject> CreateSubject(Guid semesterId, string name, int creditCount)
        {
            Subject newSub = new Subject
            {
                Id = Guid.CreateVersion7(),
                Name = name,
                Credit = creditCount,
                SemesterId = semesterId
            };
            var semesterRes = await supabaseClient.From<Semester>().Where(s => s.Id == semesterId).Get();
            Semester semester = semesterRes.Models.First();
            semester.Subjects ??= new List<Subject>();
            if (semester == null)
            {
                throw new Exception("Semester not found");
            }
            if (semester.Subjects.Any(s => s.Name == name))
            {
                throw new Exception("Subject with this name already exists in the semester");
            }
            var res = await supabaseClient
                .From<Subject>()
                .Insert(newSub);
            return await querryService.GetFullSubject(res.Models.First().Id);
        }

        public async Task<Subject> ModifySubject(Guid subjectId, string newName = "", int newCreditCount = -1)
        {
            var queryRes = await supabaseClient
                .From<Subject>()
                .Where(s => s.Id == subjectId)
                .Get();
            Subject? existingSubject = queryRes.Models.FirstOrDefault();
            if (existingSubject == null)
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
            await existingSubject.Update<Subject>();
            return await querryService.GetFullSubject(existingSubject.Id);
        }

        public async Task<Semester> RemoveSubjectFromSemester(Guid semesterId, Guid subjectId)
        {
            var semesterRes = await supabaseClient
                .From<Semester>()
                .Where(s => s.Id == semesterId)
                .Get();
            Semester? existingSemester = semesterRes.Models.FirstOrDefault();
            if (existingSemester == null)
            {
                throw new Exception("Semester not found");
            }
            var subjectRes = await supabaseClient
                .From<Subject>()
                .Where(s => s.Id == subjectId)
                .Get();
            Subject? existingSubject = subjectRes.Models.FirstOrDefault();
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
            var updatedSemesterRes = await supabaseClient
                .From<Semester>()
                .Where(s => s.Id == semesterId)
                .Get();
            return await querryService.GetFullSemester(updatedSemesterRes.Models.First().Id);
        }

        public async Task<Subject> ToggleCompletion(Guid subjectId)
        {
            var subjectRes = await supabaseClient
                .From<Subject>()
                .Where(s => s.Id == subjectId)
                .Get();
            Subject? existingSubject = subjectRes.Models.FirstOrDefault();
            if (existingSubject == null)
            {
                throw new Exception("Subject not found");
            }
            existingSubject.Completed = !existingSubject.Completed;
            await existingSubject.Update<Subject>();
            return await querryService.GetFullSubject(existingSubject.Id);
        }
    }
}
