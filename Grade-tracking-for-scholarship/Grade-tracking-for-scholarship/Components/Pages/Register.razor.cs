using Grade_tracking_for_scholarship.Services;
using Microsoft.AspNetCore.Components;

namespace Grade_tracking_for_scholarship.Components.Pages
{
    public partial class Register
    {
        [Inject]
        private IAuthService UserService { get; set; } = default!;

        private string username = string.Empty;
        private string email = string.Empty;
        private string password = string.Empty;
        private string message = string.Empty;

        private async Task RegisterUser()
        {
            var session = await UserService.RegisterAsync(email, password, username);

            message = session is null
                ? "Registration failed."
                : "Registration successful.";
        }
    }
}
