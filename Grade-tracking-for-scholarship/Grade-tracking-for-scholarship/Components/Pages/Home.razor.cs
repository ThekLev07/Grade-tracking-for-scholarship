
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
        private IProgramService ProgramService { get; set; } = default!;
        [Inject]
        private NavigationManager Navigation { get; set; } = default!;

        private string newUsername = string.Empty;
        private bool isLoading = true;

        private int requirementId;
        private float score;
        private Supabase.Gotrue.Session? currentSession;

        protected override async Task OnInitializedAsync()
        {
            isLoading = true;

            try
            {
                await SupabaseClient.InitializeAsync();

                if (SupabaseClient.Auth.CurrentUser is not null &&
                    SupabaseClient.Auth.CurrentUser.Id is not null)
                {
                    currentSession = SupabaseClient.Auth.CurrentSession;
                }
                else
                {
                    Navigation.NavigateTo("/login");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Supabase initialization error: {ex.Message}");
                await SupabaseClient.Auth.SignOut();
                Navigation.NavigateTo("/login");
            }
            finally
            {
                isLoading = false;
            }

        }

        private async Task CreateProgram()
        {
            if (currentSession?.User?.Id is null)
            {
                Navigation.NavigateTo("/login");
                return;
            }

            await ProgramService.CreateProgram(
                "Sample Program",
                Guid.Parse(currentSession.User.Id)
            );
        }
    }
}
