using Grade_tracking_for_scholarship.Models;
using Grade_tracking_for_scholarship.Models.Tables;
using Supabase;


namespace Grade_tracking_for_scholarship.Services
{
    public class ProgramService : IProgramService
    {
        private readonly Client supabaseClient;
        private readonly IQuerryService querryService;
        private readonly DataStorageService dsService;

        public ProgramService(Client supabaseClient, IQuerryService querryService, DataStorageService dsService)
        {
            this.supabaseClient = supabaseClient;
            this.querryService = querryService;
            this.dsService = dsService;
        }

        public async Task<List<UniversityProgram>> GetProgramsForUser(Guid userId)
        {
            return await querryService.GetFullProgramsForUser(userId);
        }

        public async Task<UniversityProgram> CreateProgram(string name, Guid userId)
        {
           UniversityProgram program = new UniversityProgram
            {
                Id = Guid.CreateVersion7(),
                Name = name,
                UserId = userId,
            };

            var res = await supabaseClient
                .From<UniversityProgram>()
                .Insert(program);

            UniversityProgram inserted = res.Models.First();
            dsService.AddProgram(inserted);
            return inserted;
        }

        public async Task<bool> DeleteProgram(Guid programId)
        {
            var res = await supabaseClient
                .From<UniversityProgram>()
                .Where(p => p.Id == programId)
                .Delete();

            if (res.Models.Count > 0)
            {
                dsService.RemoveProgram(programId);
            }
            return res.Models.Count > 0;
        }

        public async Task<UniversityProgram> ModifyProgram(Guid programId, string newName)
        {
            UniversityProgram? program = dsService.Programs.Find(p => p.Id == programId);

            if (program == null)
            {
                throw new Exception("Program not found");
            }
            program.Name = newName;
            await program.Update<UniversityProgram>();
            dsService.UpdateProgram(program);
            return program;
        }
    }
}
