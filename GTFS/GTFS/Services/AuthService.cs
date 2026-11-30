
using DBUser = Grade_tracking_for_scholarship.Models.Tables.User;
using Supabase.Gotrue;
using Grade_tracking_for_scholarship.Models.Tables;
namespace Grade_tracking_for_scholarship.Services;


public class AuthService : IAuthService
{
    private readonly Supabase.Client supabaseClient;
    private readonly DataStorageService ds;
    private readonly ToastService toastService;
    public AuthService(Supabase.Client supabaseClient, DataStorageService ds, ToastService toastService)
    {
        this.supabaseClient = supabaseClient;
        this.ds = ds;
        this.toastService = toastService;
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
        catch (Exception ex)
        {
            toastService.ShowError($"Error during registration: {ex.Message}");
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
        catch (Exception ex)
        {
            toastService.ShowError($"Error during login: {ex.Message}");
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
        return currentUser.GetType() == UserType.PREMIUM || currentUser.GetType() == UserType.TEMPLATE;
    }

    public async Task SetUserType(UserType userType)
    {
        var user = supabaseClient.Auth.CurrentUser;
        if (user is null)
        {
            return;
        }
        DBUser? currentUser = await supabaseClient.From<DBUser>().Where(u => u.Id == Guid.Parse(user.Id!)).Single();
        if (currentUser is null)
        {
            return;
        }
        currentUser.SetType(userType);
        await supabaseClient.From<DBUser>().Where(u => u.Id == Guid.Parse(user.Id!)).Update(currentUser);
    }

    public async Task LogoutAsync()
    {
        await supabaseClient.Auth.SignOut();
    }
}
