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

        public async Task<UniversityProgram> AddSemesterToProgram(UniversityProgram program, Semester semester){
            //Latest version of UniProgram in DB
            var queryRes = await supabaseClient.From<UniversityProgram>().Where(p => p.Id == program.Id).Get();
            UniversityProgram? existingProgram = queryRes.Models.FirstOrDefault();
            if (existingProgram == null)
            {
                throw new Exception("Program not found");
            }
            if (existingProgram.Id == semester.ProgramId)
            {
                return existingProgram; //Already linked
            }
            if (existingProgram.Semesters.Any(s => s.Id == semester.Id))
            {
                throw new Exception("Semester with this number already exists in the program");
            }
            //Latest version of Semester in DB
            var semesterRes = await supabaseClient.From<Semester>().Where(s => s.Id == semester.Id).Get();
            Semester? existingSemester = semesterRes.Models.FirstOrDefault();
            if (existingSemester != null) //Already stored in DB
            {
                var programRes = await supabaseClient.From<UniversityProgram>().Where(p => p.Id == existingSemester.ProgramId).Get();
                UniversityProgram? currentProgram = programRes.Models.FirstOrDefault();
                if (currentProgram != null && currentProgram.Id != existingProgram.Id)
                {
                    await RemoveSemesterFromProgram(existingProgram, existingSemester);
                }
            }
            semester.ProgramId = program.Id;
            var insertRes = await supabaseClient.From<Semester>().Insert(semester);
            return existingProgram;
        }

        public async Task<Semester> CreateSemester(UniversityProgram program, int number = -1)
        {
            var queryRes = await supabaseClient
                .From<UniversityProgram>()
                .Where(p => p.Id == program.Id)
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
                ProgramId = program.Id,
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

        public async Task<Semester> ModifySemester(Semester semester, int newNumber)
        {
            var res = await supabaseClient
                .From<Semester>()
                .Where(s => s.Id == semester.Id)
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

        public async Task<Semester> RemoveSemesterFromProgram(UniversityProgram program, Semester semester)
        {
            var queryRes = await supabaseClient
                .From<UniversityProgram>()
                .Where(p => p.Id == program.Id)
                .Get();
            UniversityProgram? existingProgram = queryRes.Models.FirstOrDefault();
            if (existingProgram == null)
            {
                throw new Exception("Program not found");
            }
            if (!existingProgram.Semesters.Any(s => s.Id == semester.Id))
            {
                throw new Exception("Semester not found in the program");
            }
            var res = await supabaseClient.From<Semester>().Where(s => s.Id == semester.Id).Delete();
            return res.Models.First();
        }
    }
}
