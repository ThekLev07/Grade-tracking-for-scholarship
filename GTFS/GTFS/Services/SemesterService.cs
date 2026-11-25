using Supabase;
using Grade_tracking_for_scholarship.Models.Tables;

namespace Grade_tracking_for_scholarship.Services
{
    public class SemesterService : ISemesterService
    {
        private readonly Client supabaseClient;
        private readonly IQuerryService querryService;
        private readonly DataStorageService dsService;

        public SemesterService(Client supabaseClient, IQuerryService querryService, DataStorageService dsService)
        {
            this.supabaseClient = supabaseClient;
            this.querryService = querryService;
            this.dsService = dsService;
        }

        public async Task<UniversityProgram> AddSemesterToProgram(Guid programId, Guid semesterId)
        {
            //Latest version of UniProgram in DB
            var queryRes = await supabaseClient
                .From<UniversityProgram>()
                .Where(p => p.Id == programId)
                .Get();
            var currentSemRes = await supabaseClient
                .From<Semester>()
                .Where(s => s.Id == semesterId)
                .Get();
            UniversityProgram? existingProgram = queryRes.Models.FirstOrDefault();
            Semester? semester = currentSemRes.Models.First();
            if (existingProgram == null)
            {
                throw new Exception("Program not found");
            }
            if (semester == null)
            {
                throw new Exception("Semester not found");
            }
            if (existingProgram.Id == semester.ProgramId)
            {
                return await querryService.GetFullProgram(existingProgram.Id); //Already linked
            }
            if (existingProgram.Semesters.Any(s => s.Id == semesterId))
            {
                throw new Exception("Semester with this number already exists in the program");
            }
            //Latest version of Semester in DB
            var semesterRes = await supabaseClient
                .From<Semester>()
                .Where(s => s.Id == semesterId)
                .Get();
            Semester? existingSemester = semesterRes.Models.FirstOrDefault();
            if (existingSemester != null) //Already stored in DB
            {
                var programRes = await supabaseClient
                    .From<UniversityProgram>()
                    .Where(p => p.Id == existingSemester.ProgramId)
                    .Get();
                UniversityProgram? currentProgram = programRes.Models.FirstOrDefault();
                if (currentProgram != null && currentProgram.Id != existingProgram.Id)
                {
                    await RemoveSemesterFromProgram(existingProgram.Id, existingSemester.Id);
                }
            }
            semester.ProgramId = programId;
            await supabaseClient.From<Semester>().Insert(semester);
            var updatedProgramRes = await supabaseClient
                .From<UniversityProgram>()
                .Where(p => p.Id == programId)
                .Get();
            return await querryService.GetFullProgram(updatedProgramRes.Models.First().Id);
        }

        public async Task<Semester> CreateSemester(Guid programId, int number = -1)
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
            return inserted;
        }

        public async Task<Semester> ModifySemester(Guid programId, Guid semesterId, int newNumber)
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
            return await querryService.GetFullSemester(existingSemester.Id);
        }

        public async Task<UniversityProgram> RemoveSemesterFromProgram(Guid programId, Guid semesterId)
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
            return updatedProgram;
        }

        public async Task<Semester?> CloneSemesterTemplateAsync(
            Guid templateSemesterId,
            Guid targetProgramId,
            int? year = null,
            bool? fall = null)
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
            }

            return clonedSemester;
        }
    }
}
