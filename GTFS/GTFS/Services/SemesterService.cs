using Grade_tracking_for_scholarship.Models.Tables;
using Supabase;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Grade_tracking_for_scholarship.Services
{
    public class SemesterService : ISemesterService
    {
        private readonly Client supabaseClient;
        private readonly IQuerryService querryService;
        private readonly DataStorageService dsService;
        private readonly ToastService toastService;

        public SemesterService(Client supabaseClient, IQuerryService querryService, DataStorageService dsService, ToastService toastService)
        {
            this.supabaseClient = supabaseClient;
            this.querryService = querryService;
            this.dsService = dsService;
            this.toastService = toastService;
        }

        public async Task AddSemesterToProgram(Guid programId, int number = -1)
        {
            try
            {
                UniversityProgram? existingProgram = dsService.Programs.Find(p => p.Id == programId);
                if (existingProgram == null)
                {
                    throw new Exception("Program not found");
                }
                existingProgram.Semesters ??= new List<Semester>();
                if (number == -1)
                {
                    number = 1;
                    while (existingProgram.Semesters.Any(s => s.Number == number))
                    {
                        number++;
                    }
                }
                else if (existingProgram.Semesters.Any(s => s.Number == number))
                {
                    throw new Exception($"Semester number {number} already exists for this program");
                }
                Semester newSemester = new Semester
                {
                    Id = Guid.CreateVersion7(),
                    ProgramId = programId,
                    Year = DateTime.Now.Year,
                    Fall = false,
                    Number = number,
                };

                var res = await supabaseClient
                    .From<Semester>()
                    .Insert(newSemester);
                Semester inserted = res.Models.First();
                dsService.AddSemesterToProgram(programId, inserted);
                toastService.ShowSuccess($"Semester added to program successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error adding semester to program: {ex.Message}");
            }
        }

        public async Task ModifySemester(Guid programId, Guid semesterId, int newNumber)
        {
            try
            {
                UniversityProgram? existingProgram = dsService.Programs
                    .Find(p => p.Id == programId);
                if (existingProgram == null)
                {
                    throw new Exception("Program not found");
                }
                existingProgram.Semesters ??= new List<Semester>();
                Semester? existingSemester = existingProgram.Semesters?
                    .Find(s => s.Id == semesterId);
                if (existingSemester == null)
                {
                    throw new Exception("Semester not found");
                }
                if (existingProgram.Semesters!.Any(s => s.Number == newNumber && s.Id != existingSemester.Id))
                {
                    throw new Exception($"Semester number {newNumber} already exists for this program");
                }

                existingSemester.Number = newNumber;

                var res = await existingSemester.Update<Semester>();
                Semester updated = res.Models.First();
                dsService.UpdateSemester(updated);
                toastService.ShowSuccess($"Semester modified successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error modifying semester: {ex.Message}");
            }
        }

        public async Task RemoveSemesterFromProgram(Guid programId, Guid semesterId)
        {
            try
            {
                UniversityProgram? existingProgram = dsService.Programs
                    .Find(p => p.Id == programId);
                if (existingProgram == null)
                {
                    throw new Exception("Program not found");
                }
                existingProgram.Semesters ??= new List<Semester>();

                if (!existingProgram.Semesters.Any(s => s.Id == semesterId))
                {
                    throw new Exception("Semester not found in the program");
                }
                var res = await supabaseClient
                    .From<Semester>()
                    .Where(s => s.Id == semesterId)
                    .Delete();
                Semester deleted = res.Models.First();
                dsService.RemoveSemesterFromProgram(programId, semesterId);
                UniversityProgram? updatedProgram = dsService.Programs.Find(p => p.Id == programId);
                if (updatedProgram == null)
                {
                    throw new Exception("Program not found after deletion");
                }
                toastService.ShowSuccess($"Semester removed successfully.");
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error removing semester from program: {ex.Message}");
            }
        }

        public async Task CloneSemesterTemplateAsync(
            Guid templateSemesterId,
            Guid targetProgramId,
            int? year = null,
            bool? fall = null)
        {
            try
            {
                var rpcParams = new Dictionary<string, object?>
                {
                    { "source_semester_id", templateSemesterId },
                    { "target_program_id", targetProgramId },
                    { "target_year", year },
                    { "target_fall", fall }
                };

                Guid newSemesterId = await supabaseClient.Rpc<Guid>("clone_semester_template", rpcParams);

                var clonedSemester = await supabaseClient
                    .From<Semester>()
                    .Select("*,subject(*,requirement(*),statistic_group(*,requirement_statistic_group(*)))")
                    .Where(s => s.Id == newSemesterId)
                    .Single();

                if (clonedSemester != null)
                {
                    dsService.AddSemesterToProgram(clonedSemester.ProgramId, clonedSemester);
                    toastService.ShowSuccess($"Semester template cloned successfully.");
                }
            }
            catch (Exception ex)
            {
                toastService.ShowError($"Error cloning semester template: {ex.Message}");
            }
        }
    }
}
