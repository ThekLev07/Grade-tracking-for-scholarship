
using Grade_tracking_for_scholarship.Models;
using Grade_tracking_for_scholarship.Models.Tables;
using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;
using Supabase;

namespace Grade_tracking_for_scholarship.Components.Pages
{
    public partial class Home
    {
        [Inject]
        private Client SupabaseClient { get; set; } = default!;
        [Inject]
        private ICourseService CourseService { get; set; } = default!;


        private List<User> users = new();
        private string newUsername = string.Empty;
        private bool isLoading = true;
        private Semester? currentSemester;
        private Subject? currentSubject;

        private int requirementId;
        private float score;
        private Supabase.Gotrue.Session? currentSession;

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;

            try
            {
                await SupabaseClient.InitializeAsync();

                if (SupabaseClient.Auth.CurrentUser is not null)
                {
                    //Load data
                    currentSession = SupabaseClient.Auth.CurrentSession;
                    currentSemester = CourseService.BuildDemoSemester();
                    currentSubject = CourseService.GetSubjects(currentSemester).FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Supabase initialization error: {ex.Message}");
                await SupabaseClient.Auth.SignOut();
            }
            finally
            {
                isLoading = false;
            }

        }

        private async Task AddScore()
        {
            currentSubject?.AddScoreForRequirement(requirementId,score);
        }
    }
}
