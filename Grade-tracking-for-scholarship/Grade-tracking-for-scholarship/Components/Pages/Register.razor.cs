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
        private bool isLoading = false;

        private async Task RegisterUser()
        {
            if (isLoading)
                return;

            isLoading = true;
            try
            {
                await UserService.RegisterAsync(username, email, password);
            }
            catch (Exception ex)
            {
                message = $"Registration failed: {ex.Message}";
            }
            finally
            {
                isLoading = false;
            }
        }
    }
}
