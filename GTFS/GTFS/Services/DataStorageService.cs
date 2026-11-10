using Grade_tracking_for_scholarship.Components.Pages;
using Grade_tracking_for_scholarship.Models;
using Grade_tracking_for_scholarship.Models.Tables;
using Microsoft.AspNetCore.Components;
using MyMauiApp;
using Supabase;
using Supabase.Interfaces;
using System.Diagnostics;

namespace Grade_tracking_for_scholarship.Services
{
    public class DataStorageService
    {
        private /*readonly*/ Supabase.Client supabaseClient;
        public event Action? OnStateChanged;
        public List<UniversityProgram> Programs { get; private set; } = new();
        [Inject]
        private DataStorageService DataStorage { get; set; } = default!;

        public DataStorageService(Supabase.Client supabase)
        {
            AsyncCtor(supabase);
        }
        async Task AsyncCtor(Supabase.Client supabase)
        {
            if (supabase is null)
            {
                var options = new SupabaseOptions
                {
                    AutoRefreshToken = true,
                    AutoConnectRealtime = true,
                    SessionHandler = new SessionPersistence()
                };

                supabase = new Supabase.Client(SupabaseSecrets.Url, SupabaseSecrets.AnonKey, options);
                await supabase.InitializeAsync();

                if (supabase.Auth.CurrentUser is not null &&
                    supabase.Auth.CurrentUser.Id is not null)
                {
                    var currentSession = supabase.Auth.CurrentSession;
                    _ = currentSession.User.Id;
                }

            }
            supabaseClient = supabase;
            System.Diagnostics.Debug.WriteLine(supabaseClient);
            System.Diagnostics.Debug.WriteLine(supabaseClient.Auth);
            System.Diagnostics.Debug.WriteLine(supabaseClient.Auth.CurrentUser);
            LoadProgramsAsync(Guid.Parse(supabaseClient.Auth.CurrentUser?.Id));
        }
        public async Task LoadProgramsAsync(Guid userId)
        {
            //System.Diagnostics.Debug.WriteLine("STARTED LOADING");
            string currentUserId = supabaseClient.Auth.CurrentUser!.Id!;
            var res = await supabaseClient
                .From<UniversityProgram>()
                .SelectDeep()
                .Get();
            foreach (var p in res.Models) p.Semesters ??= new List<Semester>();
            Programs = res.Models.ToList();

            //System.Diagnostics.Debug.WriteLine($"Loaded programs: {Programs.Count}");
            NotifyStateChanged();
        }
        private void NotifyStateChanged() => OnStateChanged?.Invoke();

        #region Program Management

        public void AddProgram(UniversityProgram program)
        {
            if (!Programs.Any(p => p.Id == program.Id))
            {
                Programs.Add(program);
                NotifyStateChanged();
            }
            else
            {
                throw new Exception("Local Storage Error: Program already exists");
            }
        }

        public void RemoveProgram(Guid programId)
        {
            UniversityProgram? programToRemove = Programs.FirstOrDefault(p => p.Id == programId);
            if (programToRemove != null)
            {
                Programs.Remove(programToRemove);
                NotifyStateChanged();
            }
            else
            {
                throw new Exception("Local Storage Error: Program not found");
            }
        }

        public void UpdateProgram(UniversityProgram updatedProgram)
        {
            int index = Programs.FindIndex(p => p.Id == updatedProgram.Id);
            if (index != -1)
            {
                Programs[index] = updatedProgram;
                NotifyStateChanged();
            }
            else
            {
                throw new Exception("Local Storage Error: Program not found");
            }
        }
        #endregion

        #region Semester Management

        public void AddSemesterToProgram(Guid programId, Semester semester)
        {
            UniversityProgram? program = Programs.FirstOrDefault(p => p.Id == programId);
            if (program != null)
            {
                program.Semesters ??= new List<Semester>();
                if (!program.HasSemesterWithId(semester.Id))
                {
                    program.Semesters.Add(semester);
                    NotifyStateChanged();
                }
                else
                {
                    throw new Exception("Local Storage Error: Semester already exists in the program");
                }
            }
            else
            {
                throw new Exception("Local Storage Error: Program not found");
            }
        }

        public void RemoveSemesterFromProgram(Guid programId, Guid semesterId)
        {
            UniversityProgram? program = Programs.FirstOrDefault(p => p.Id == programId);
            if (program != null)
            {
                Semester? semesterToRemove = program.Semesters?.FirstOrDefault(s => s.Id == semesterId);
                if (semesterToRemove != null)
                {
                    program.Semesters?.Remove(semesterToRemove);
                    NotifyStateChanged();
                }
                else
                {
                    throw new Exception("Local Storage Error: Semester not found in the program");
                }
            }
            else
            {
                throw new Exception("Local Storage Error: Program not found");
            }
        }

        public void UpdateSemester(Semester updatedSemester)
        {
            UniversityProgram? program = Programs.FirstOrDefault(p => p.Id == updatedSemester.ProgramId);
            if (program != null)
            {
                int index = program.Semesters?.FindIndex(s => s.Id == updatedSemester.Id) ?? -1;
                if (index != -1)
                {
                    program.Semesters![index] = updatedSemester;
                    NotifyStateChanged();
                }
                else
                {
                    throw new Exception("Local Storage Error: Semester not found in the program");
                }
            }
            else
            {
                throw new Exception("Local Storage Error: Program not found");
            }
        }

        #endregion

    }
}
