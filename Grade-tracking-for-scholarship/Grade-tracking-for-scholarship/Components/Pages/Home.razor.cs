
using Grade_tracking_for_scholarship.Models;
using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;
using MyMauiApp.Models;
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

        protected override async Task OnInitializedAsync()
        {
            currentSemester = CourseService.BuildDemoSemester();
            currentSubject = CourseService.GetSubjects(currentSemester).FirstOrDefault();
            await SupabaseClient.InitializeAsync();
            await LoadUsersAsync();
        }

        private async Task AddScore()
        {
            currentSubject?.AddScoreForRequirement(requirementId,score);
        }

        private async Task LoadUsersAsync()
        {
            isLoading = true;
            var response = await SupabaseClient
                .From<User>()
                .Order(x => x.CreatedAt, Supabase.Postgrest.Constants.Ordering.Descending)
                .Get();

            users = response.Models;
            isLoading = false;
        }

        private async Task AddUserAsync()
        {
            if (string.IsNullOrWhiteSpace(newUsername)) return;

            var newUser = new User { Username = newUsername };
            await SupabaseClient.From<User>().Insert(newUser);

            newUsername = string.Empty;
            await LoadUsersAsync();
        }

        private async Task DeleteAsync(User user)
        {
            await user.Delete<User>();
            users.Remove(user);
        }
    }
}
