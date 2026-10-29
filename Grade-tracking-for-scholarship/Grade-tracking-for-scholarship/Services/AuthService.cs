

using Supabase.Gotrue;
using Microsoft.AspNetCore.Components;


namespace Grade_tracking_for_scholarship.Services;

public class AuthService : IAuthService
{
    private readonly Supabase.Client supabaseClient;
    public AuthService(Supabase.Client supabaseClient)
    {
        this.supabaseClient = supabaseClient;
    }

    public async Task<Session> RegisterAsync(string email, string password, string username)
    {
        try
        {
            var options = new SignUpOptions
            {
                Data = new Dictionary<string, object>
                {
                    { "username", username }
                }
            };
            Session? session = await supabaseClient.Auth.SignUp(email, password, options);

            if (session?.User is not null)
            {
                return session;
            }
        }
        catch (Exception ex)
        {
        }
        return null!;
    }

    public async Task<Session> LoginAsync(string email, string password)
    {
        try
        {
            Session? session = await supabaseClient.Auth.SignIn(email, password);

            if (session?.User is not null)
            {
                return session;
            }
        }
        catch (Exception ex)
        {
        }
        return null!;
    }

    public async Task LogoutAsync()
    {
        await supabaseClient.Auth.SignOut();
    }
}
