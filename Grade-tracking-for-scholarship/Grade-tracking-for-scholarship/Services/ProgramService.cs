using Grade_tracking_for_scholarship.Models;
using Grade_tracking_for_scholarship.Models.Tables;
using Supabase;


namespace Grade_tracking_for_scholarship.Services
{
    public class ProgramService : IProgramService
    {
        private readonly Client supabaseClient;
        private readonly IQuerryService querryService;

        public ProgramService(Client supabaseClient, IQuerryService querryService)
        {
            this.supabaseClient = supabaseClient;
            this.querryService = querryService;
        }

        public Task<List<UniversityProgram>> GetProgramsForUser(Guid userId)
        {
            return querryService.GetFullProgramsForUser(userId);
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
            return await querryService.GetFullProgram(res.Models.First().Id);
        }

        public async Task<bool> DeleteProgram(Guid programId)
        {
            var res = await supabaseClient.From<UniversityProgram>().Where(p => p.Id == programId).Delete();
            return res.Models.Count > 0;
        }

        private async Task<UniversityProgram> GetProgram(UniversityProgram program)
        {
            return await querryService.GetFullProgram(program.Id);
        }

        public async Task<UniversityProgram> ModifyProgram(Guid programId, string newName)
        {
            UniversityProgram program = await GetProgram(new UniversityProgram { Id = programId });
            if (program == null)
            {
                throw new Exception("Program not found");
            }
            program.Name = newName;
            await program.Update<UniversityProgram>();
            return await querryService.GetFullProgram(program.Id);
        }
    }
}
