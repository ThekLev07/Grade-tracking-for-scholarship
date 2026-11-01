using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;

namespace Grade_tracking_for_scholarship.Components.Pages
{
    public partial class Login
    {
        [Inject]
        private IAuthService UserService { get; set; } = default!;

        private string email = string.Empty;
        private string password = string.Empty;
        private string message = string.Empty;

        private async Task LoginUser()
        {
            var session = await UserService.LoginAsync(email, password);

            message = session is null
                ? "Login failed."
                : "Login successful.";
        }

        private async Task LogoutUser()
        {
            try
            {
                await UserService.LogoutAsync();
                message = "Logout successful.";
            }
            catch
            {
                message = "Logout failed.";
            }
        }
    }
}
