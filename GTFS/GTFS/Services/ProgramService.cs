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
        private readonly ToastService toastService;

        public ProgramService(Client supabaseClient, IQuerryService querryService, DataStorageService dsService, ToastService toastService)
        {
            this.supabaseClient = supabaseClient;
            this.querryService = querryService;
            this.dsService = dsService;
            this.toastService = toastService;
        }

        public async Task<List<UniversityProgram>> GetProgramsForUser(Guid userId)
        {
            return await querryService.GetFullProgramsForUser(userId);
        }

        public async Task CreateProgram(string name, Guid userId)
        {
            try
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
                toastService.ShowSuccess($"Program created successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error creating program: {ex.Message}");
            }
        }

        public async Task DeleteProgram(Guid programId)
        {
            try
            {
                var res = await supabaseClient
                    .From<UniversityProgram>()
                    .Where(p => p.Id == programId)
                    .Delete();

                if (res.Models.Count > 0)
                {
                    dsService.RemoveProgram(programId);
                    toastService.ShowSuccess($"Program deleted successfully.");
                }
                else
                {
                    throw new Exception("Program not found");
                }
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error deleting program: {ex.Message}");
            }
        }

        public async Task ModifyProgram(Guid programId, string newName)
        {
            try
            {
                UniversityProgram? program = dsService.Programs.Find(p => p.Id == programId);

                if (program == null)
                {
                    throw new Exception("Program not found");
                }
                program.Name = newName;
                await program.Update<UniversityProgram>();
                dsService.UpdateProgram(program);
                toastService.ShowSuccess($"Program modified successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error modifying program: {ex.Message}");
            }
        }
    }
}
