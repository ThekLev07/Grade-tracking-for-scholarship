using Supabase;
using Grade_tracking_for_scholarship.Models.Tables;

namespace Grade_tracking_for_scholarship.Services
{
    public class SemesterService : ISemesterService
    {
        private readonly Client supabaseClient;

        public SemesterService(Client supabaseClient)
        {
            this.supabaseClient = supabaseClient;
        }

        public async Task<UniversityProgram> AddSemesterToProgram(Guid programId, Guid semesterId){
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
                return existingProgram; //Already linked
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
            return updatedProgramRes.Models.First();
        }

        public async Task<Semester> CreateSemester(Guid programId, int number = -1)
        {
            var queryRes = await supabaseClient
                .From<UniversityProgram>()
                .Where(p => p.Id == programId)
                .Get();
            UniversityProgram? existingProgram = queryRes.Models.FirstOrDefault();
            if (existingProgram == null)
            {
                throw new Exception("Program not found");
            }
            if (number == -1)
            {
                number = existingProgram.Semesters.Count + 1;
            }
            else if (existingProgram.Semesters.Any(s => s.Number == number))
            {
                throw new Exception($"Semester number {number} already exists for this program");
            }
            Semester newSemester = new Semester
            {
                Id = Guid.NewGuid(),
                ProgramId = programId,
                Year = DateTime.Now.Year,
                Fall = false,
                Number = number,
                Subjects = new List<Subject>()
            };
            var res = await supabaseClient
                .From<Semester>()
                .Insert(newSemester);
            return res.Models.First(); 
        }

        public async Task<Semester> ModifySemester(Guid semesterId, int newNumber)
        {
            var res = await supabaseClient
                .From<Semester>()
                .Where(s => s.Id == semesterId)
                .Get();
            Semester? existingSemester = res.Models.FirstOrDefault();
            if (existingSemester == null)
            {
                throw new Exception("Semester not found");
            }
            var programRes = await supabaseClient
                .From<UniversityProgram>()
                .Where(p => p.Id == existingSemester.ProgramId)
                .Get();
            UniversityProgram? existingProgram = programRes.Models.FirstOrDefault();
            if (existingProgram == null)
            {
                throw new Exception("Program not found");
            }
            if (existingProgram.Semesters.Any(s => s.Number == newNumber && s.Id != existingSemester.Id))
            {
                throw new Exception($"Semester number {newNumber} already exists for this program");
            }
            existingSemester.Number = newNumber;
            var updateRes = await existingSemester.Update<Semester>();
            return updateRes.Models.First();
        }

        public async Task<UniversityProgram> RemoveSemesterFromProgram(Guid programId, Guid semesterId)
        {
            var queryRes = await supabaseClient
                .From<UniversityProgram>()
                .Where(p => p.Id == programId)
                .Get();
            UniversityProgram? existingProgram = queryRes.Models.FirstOrDefault();
            if (existingProgram == null)
            {
                throw new Exception("Program not found");
            }
            if (!existingProgram.Semesters.Any(s => s.Id == semesterId))
            {
                throw new Exception("Semester not found in the program");
            }
            var res = await supabaseClient
                .From<Semester>()
                .Where(s => s.Id == semesterId)
                .Delete();
            var updatedProgramRes = await supabaseClient
                .From<UniversityProgram>()
                .Where(p => p.Id == existingProgram.Id)
                .Get();
            UniversityProgram updatedProgram = updatedProgramRes.Models.First();
            return updatedProgram;
        }
    }
}
