
using DBUser = Grade_tracking_for_scholarship.Models.Tables.User;
using Supabase.Gotrue;
using Grade_tracking_for_scholarship.Models.Tables;
namespace Grade_tracking_for_scholarship.Services;


public class AuthService : IAuthService
{
    private readonly Supabase.Client supabaseClient;
    private readonly DataStorageService ds;
    public AuthService(Supabase.Client supabaseClient, DataStorageService ds)
    {
        this.supabaseClient = supabaseClient;
        this.ds = ds;
    }

    public async Task<Session?> RegisterAsync(string email, string password, string username)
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
        catch
        {
        }
        return null;
    }

    public async Task<Session?> LoginAsync(string email, string password)
    {
        try
        {
            Session? session = await supabaseClient.Auth.SignIn(email, password);

            if (session?.User is not null)
            {
                await ds.LoadProgramsAsync(Guid.Parse(session.User.Id!));
                return session;
            }
        }
        catch
        {
        }
        return null;
    }

    public async Task<bool> IsPremiumUser()
    {
        var user = supabaseClient.Auth.CurrentUser;
        if (user is null)
        {
            return false;
        }
        DBUser? currentUser = await supabaseClient.From<DBUser>().Where(u => u.Id == Guid.Parse(user.Id!)).Single();
        if (currentUser is null)
        {
            return false;
        }
        return currentUser.GetType() == UserType.PREMIUM;
    }

    public async Task LogoutAsync()
    {
        await supabaseClient.Auth.SignOut();
    }
}
