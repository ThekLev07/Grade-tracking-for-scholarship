using Supabase.Gotrue;

namespace Grade_tracking_for_scholarship.Services;

public interface IAuthService
{
    Task<Session?> RegisterAsync(string email, string password, string username);

    Task<Session?> LoginAsync(string email, string password);

    Task LogoutAsync();
}
