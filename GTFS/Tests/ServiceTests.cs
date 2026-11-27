using Grade_tracking_for_scholarship.Models;
using Grade_tracking_for_scholarship.Models.Tables;
using Grade_tracking_for_scholarship.Services;
using MyMauiApp;
using Supabase;
using System.Diagnostics;
using System.Net.Http.Headers;

namespace Tests
{
    [DoNotParallelizeAttribute] //Cant parallelize due to database async operations
    [TestClass]
    public class ServiceTests
    {
        const string testEmail = "test@2";
        const string testPassword = "testtest";
        readonly Guid testUserGuid;
        const string testGuidString = "71287116-6aa8-43e1-870c-a33b9cd62894";

        private static IAuthService userService;
        private static IQuerryService querryService;
        private static IProgramService programService;
        private static ISemesterService semesterService;
        private static ISubjectService subjectService;
        Supabase.Gotrue.Session globalSession;
        public ServiceTests()
        {
            testUserGuid = Guid.Parse(testGuidString);
        }
        [ClassInitialize]
        public static void ClassInit(TestContext context)
        {
            var options = new SupabaseOptions
            {
                AutoRefreshToken = true,
                AutoConnectRealtime = true,
                SessionHandler = new SessionPersistence()
            };

            Supabase.Client client = new Supabase.Client(SupabaseSecrets.Url, SupabaseSecrets.AnonKey, options);
            DataStorageService storageService = new DataStorageService(client);
            userService = new AuthService(client, storageService);
            querryService = new QuerryService(client, storageService);
            programService = new ProgramService(client, querryService, storageService);
            semesterService = new SemesterService(client, querryService, storageService);
            subjectService = new SubjectService(client, querryService, storageService);
        }
        [TestCleanup]
        [TestInitialize]
        public async Task ClearTestPrograms()
        {
            List<UniversityProgram> programs = new();
            programs = await programService.GetProgramsForUser(testUserGuid);
            List<Task> deletionTasks = new();
            foreach (UniversityProgram program in programs)
            {
                deletionTasks.Add(programService.DeleteProgram(program.Id));
            }
            await Task.WhenAll(deletionTasks);
        }
        [TestMethod]
        public async Task LoginTest()
        {
            Assert.IsNotNull(userService, "UserService was null");
            Supabase.Gotrue.Session? session = await Login();
            Assert.IsNotNull(session, "Session was null");
        }

        private static async Task<Supabase.Gotrue.Session?> Login()
        {
            return await userService.LoginAsync(testEmail, testPassword);
        }

        [TestMethod]
        public async Task AddProgramTest()
        {
            string TestName = "Test program";
            UniversityProgram program = await AddProgram(TestName);
            Assert.AreEqual(program.Name, TestName);
        }
        [TestMethod]
        public async Task AddSemesterTest()
        {
            Semester semester = await AddSemester();
            Assert.AreEqual(1, semester.Number);
        }
        [TestMethod]
        public async Task AddSubjectTest()
        {
            int credit = 3;
            string subjectName = "Test subject";
            Subject subject = await AddSubject(credit, subjectName);
            Assert.AreEqual(credit, subject.Credit);
            Assert.AreEqual(subjectName, subject.Name);
        }

        private async Task<Subject> AddSubject(int credit = 1, string subjectName = "Test subject")
        {
            Semester semester = await AddSemester();
            Subject subject = await subjectService.AddSubjectToSemester(semester.Id, subjectName, credit);
            await subjectService.AddSubjectToSemester(semester.Id, subject.Id);
            return subject;
        }

        private async Task<Semester> AddSemester()
        {
            UniversityProgram program = await AddProgram();
            Semester semester = await semesterService.AddSemesterToProgram(program.Id);
            await semesterService.AddSemesterToProgram(program.Id,semester.Id);

            return semester;
        }

        private async Task<UniversityProgram> AddProgram(string testProgramName = "Test program")
        {
            await Login();
            UniversityProgram program = await programService.CreateProgram(testProgramName, testUserGuid);
            return program;
        }
    }
}
