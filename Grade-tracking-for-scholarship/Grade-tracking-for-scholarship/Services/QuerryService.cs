using Grade_tracking_for_scholarship.Models.Tables;
using Grade_tracking_for_scholarship.Models;
using Supabase;

namespace Grade_tracking_for_scholarship.Services
{
    public class QuerryService : IQuerryService
    {
        private readonly Client supabaseClient;

        public QuerryService(Client supabaseClient)
        {
            this.supabaseClient = supabaseClient;
        }
        public async Task<List<UniversityProgram>> GetFullProgramsForUser(Guid userId)
        {
            string currentUserId = supabaseClient.Auth.CurrentUser?.Id;
            var res = await supabaseClient
                .From<UniversityProgram>()
                .SelectDeep()
                //.Where(p => p.UserId == userId)
                .Get();

            System.Diagnostics.Debug.WriteLine($"NYERS JSON VÁLASZ: {res.Content}");

            // 2. Sikerült-e a C#-nak ezt objektumokká alakítani?
            System.Diagnostics.Debug.WriteLine($"FELDOLGOZOTT MODELLEK SZÁMA: {res.Models.Count}");

            // 3. (Opcionális) Térjünk vissza a Where-es szűréssel memóriában
            foreach (var p in res.Models) p.Semesters ??= new List<Semester>();
            return res.Models.Where(p => p.UserId == userId).ToList();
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
