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
        private string message = string.Empty;

        private async Task LoginUser()
        {
            try
            {
                var session = await UserService.LoginAsync(email, password);

                if (session is null)
                {
                    message = "Login failed.";
                    return;
                }

                await AuthStateProvider.RefreshAuthenticationStateAsync();

                message = "Login successful.";

                Navigation.NavigateTo("/");
            }
            catch (Exception ex)
            {
                message = $"Login failed: {ex.Message}";
            }
        }

        private async Task LogoutUser()
        {
            try
            {
                await UserService.LogoutAsync();

                await AuthStateProvider.RefreshAuthenticationStateAsync();

                message = "Logout successful.";

                Navigation.NavigateTo("/login");
            }
            catch (Exception ex)
            {
                message = $"Logout failed: {ex.Message}";
            }
        }
    }
}
