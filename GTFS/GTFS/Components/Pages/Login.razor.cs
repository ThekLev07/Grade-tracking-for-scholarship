using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;

namespace Grade_tracking_for_scholarship.Components.Pages
{
    public partial class Login
    {
        [Inject]
        private IAuthService UserService { get; set; } = default!;

        [Inject]
        private SupabaseAuthenticationStateProvider AuthStateProvider { get; set; } = default!;

        [Inject]
        private NavigationManager Navigation { get; set; } = default!;

        private string email = string.Empty;
        private string password = string.Empty;
        //private string message = string.Empty;
        private bool isLoading = false;

        private async Task LoginUser()
        {
            if (isLoading) return;
            isLoading = true;
            var session = await UserService.LoginAsync(email, password);
            if (await UserService.IsPremiumUser())
            {
                MainPage.HideAd();
            }
            else
            {
                MainPage.ShowAd();
            }
            isLoading = true;

            if (session is null)
            {
                isLoading = false;
                return;
            }
            await AuthStateProvider.RefreshAuthenticationStateAsync();
            Navigation.NavigateTo("/");

            isLoading = false;
        }

        private async Task LogoutUser()
        {
            if (isLoading) return;
            isLoading = true;

            await UserService.LogoutAsync();

            await AuthStateProvider.RefreshAuthenticationStateAsync();

            Navigation.NavigateTo("/login");
            isLoading = false;
        }
    }
}
