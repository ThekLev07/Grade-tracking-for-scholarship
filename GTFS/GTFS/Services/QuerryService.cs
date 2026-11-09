using Grade_tracking_for_scholarship.Models.Tables;
using Grade_tracking_for_scholarship.Models;
using Supabase;

namespace Grade_tracking_for_scholarship.Services
{
    public class QuerryService : IQuerryService
    {
        private readonly Client supabaseClient;
        private readonly DataStorageService dsService;

        public QuerryService(Client supabaseClient, DataStorageService dsService)
        {
            this.supabaseClient = supabaseClient;
            this.dsService = dsService;
        }
        public async Task<List<UniversityProgram>> GetFullProgramsForUser(Guid userId)
        {
            string currentUserId = supabaseClient.Auth.CurrentUser?.Id;
            var res = await supabaseClient
                .From<UniversityProgram>()
                .SelectDeep()
                //.Where(p => p.UserId == userId)
                .Get();

            //System.Diagnostics.Debug.WriteLine($"NYERS JSON VÁLASZ: {res.Content}");

            //System.Diagnostics.Debug.WriteLine($"FELDOLGOZOTT MODELLEK SZÁMA: {res.Models.Count}");
            foreach (var p in res.Models) p.Semesters ??= new List<Semester>();
            List<UniversityProgram> programs = res.Models.Where(p => p.UserId == userId).ToList();
            return programs;
            //return res.Models;
        }

        public async Task<UniversityProgram> GetFullProgram(Guid programId)
        {
            var res = await supabaseClient
                .From<UniversityProgram>()
                //.SelectDeep()
                .Where(p => p.Id == programId)
                .Single();

            if (res == null)
            {
                throw new Exception("Program not found");
            }
            return res;
        }

        public async Task<Requirement> GetFullRequirement(Guid requirementId)
        {
            var res = await supabaseClient
                .From<Requirement>()
                //.SelectDeep()
                .Where(s => s.Id == requirementId)
                .Single();

            if (res == null)
            {
                throw new Exception("Requirement not found");
            }
            return res;
        }

        public async Task<Semester> GetFullSemester(Guid semesterId)
        {
            var res = await supabaseClient
                .From<Semester>()
                //.SelectDeep()
                .Where(s => s.Id == semesterId)
                .Single();

            if (res == null)
            {
                throw new Exception("Semester not found");
            }
            return res;
        }

        public async Task<StatisticGroup> GetFullStatisticGroup(Guid groupId)
        {
            var res = await supabaseClient
                .From<StatisticGroup>()
                //.SelectDeep()
                .Where(s => s.Id == groupId)
                .Single();

            if (res == null)
            {
                throw new Exception("StatisticGroup not found");
            }
            return res;
        }
            
        public async Task<Subject> GetFullSubject(Guid subjectId)
        {
            var res = await supabaseClient
                .From<Subject>()
                //.SelectDeep()
                .Where(s => s.Id == subjectId)
                .Single();

            if (res == null)
            {
                throw new Exception("Subject not found");
            }
            return res;
        }
    }
}
