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

        public async Task<Guid> CreateProgram(string name, Guid userId)
        {
           UniversityProgram program = new UniversityProgram
            {
                Id = Guid.NewGuid(),
                Name = name,
                UserId = userId,
                Semesters = new List<Semester>()
            };
            var res = await supabaseClient.From<UniversityProgram>().Insert(program);
            return res.Models.First().Id;
        }

        public Task<bool> DeleteProgram(Guid programId)
        {
            
            throw new NotImplementedException();
        }

        public Task<IReadOnlyList<Semester>> GetSemesters(Guid programId)
        {
            throw new NotImplementedException();
        }

        public void ModifyProgram(Guid programId, string newName)
        {
            throw new NotImplementedException();
        }
    }
}
