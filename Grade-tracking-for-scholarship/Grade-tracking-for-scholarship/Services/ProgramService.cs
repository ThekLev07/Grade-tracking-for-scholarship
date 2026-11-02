using Grade_tracking_for_scholarship.Models.Tables;
using Microsoft.AspNetCore.Components;
using Supabase;


namespace Grade_tracking_for_scholarship.Services
{
    public class ProgramService : IProgramService
    {
        private readonly Client supabaseClient;

        public ProgramService(Client supabaseClient)
        {
            this.supabaseClient = supabaseClient;
        }

        public async Task<List<UniversityProgram>> GetProgramsForUser(Guid userId)
        {
            var res = await supabaseClient.From<UniversityProgram>().Where(p => p.UserId == userId).Get();
            return res.Models;
        }

        public async Task<UniversityProgram> CreateProgram(string name, Guid userId)
        {
           UniversityProgram program = new UniversityProgram
            {
                Id = Guid.NewGuid(),
                Name = name,
                UserId = userId,
                Semesters = new List<Semester>()
            };
            var res = await supabaseClient.From<UniversityProgram>().Insert(program);
            return res.Models.First();
        }

        public async Task<bool> DeleteProgram(Guid programId)
        {
            var res = await supabaseClient.From<UniversityProgram>().Where(p => p.Id == programId).Delete();
            return res.Models.Count > 0;
        }

        private async Task<UniversityProgram> GetProgram(UniversityProgram program)
        {
            var res = supabaseClient
                .From<UniversityProgram>()
                .Where(p => p.Id == program.Id)
                .Get();
            return await Task.FromResult( res.Result.Models.First()); 
        }

        public async Task<UniversityProgram> ModifyProgram(Guid programId, string newName)
        {
            UniversityProgram program = await GetProgram(new UniversityProgram { Id = programId });
            if (program == null)
            {
                throw new Exception("Program not found");
            }
            program.Name = newName;
            var res = await program.Update<UniversityProgram>();
            return await Task.FromResult(res.Models.First());
        }
    }
}
