using Grade_tracking_for_scholarship.Components.Pages;
using Grade_tracking_for_scholarship.Models.Tables;
using Grade_tracking_for_scholarship.Models;

using Supabase.Interfaces;
using System.Diagnostics;

namespace Grade_tracking_for_scholarship.Services
{
    public class DataStorageService
    {
        private readonly Supabase.Client supabaseClient;
        public event Action? OnStateChanged;
        public List<UniversityProgram> Programs { get; private set; } = new();

        public DataStorageService(Supabase.Client supabase)
        {
            System.Diagnostics.Debug.WriteLine($"CONSTRUCTOR");
            supabaseClient = supabase;
            LoadProgramsAsync(Guid.Parse(supabaseClient.Auth.CurrentUser?.Id));
        }

        public async Task LoadProgramsAsync(Guid userId)
        {
            System.Diagnostics.Debug.WriteLine("STARTED LOADING");
            string currentUserId = supabaseClient.Auth.CurrentUser?.Id;
            var res = await supabaseClient
                .From<UniversityProgram>()
                .SelectDeep()
                //.Where(p => p.UserId == userId)
                .Get();
            foreach (var p in res.Models) p.Semesters ??= new List<Semester>();
            Programs = res.Models.Where(p => p.UserId == userId).ToList();

            System.Diagnostics.Debug.WriteLine($"Loaded programs: {Programs.Count}");
            NotifyStateChanged();
        }

        public void AddProgram(UniversityProgram program)
        {
            if (Programs.Any(p => p.Id == program.Id))
            {
                throw new InvalidOperationException("Program with the same ID already exists.");
            }
            Programs.Add(program);
            System.Diagnostics.Debug.WriteLine($"Program added: {program.Name} (ID: {program.Id})");
            NotifyStateChanged();
        }

        private void NotifyStateChanged() => OnStateChanged?.Invoke();
    }
}
