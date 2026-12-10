
using DBUser = Grade_tracking_for_scholarship.Models.Tables.User;
using Supabase.Gotrue;
using Grade_tracking_for_scholarship.Models.Tables;
using System.Text.Json;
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
                toastService.ShowSuccess($"Registration successful for {session.User.Email}");
                return session;
            }
        }
        catch (Exception ex)
        {
            toastService.ShowError(GetErrorMessage(ex));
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
                toastService.ShowSuccess($"Welcome back, {session.User.Email}!");
                return session;
            }
        }
        catch (Exception ex)
        {
            toastService.ShowError(GetErrorMessage(ex));
        }
        return null;
    }

    private static string GetErrorMessage(Exception exception)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(exception.Message);
            if (document.RootElement.TryGetProperty("msg", out JsonElement message) &&
                message.ValueKind == JsonValueKind.String)
            {
                return message.GetString() ?? exception.Message;
            }
        }
        catch (JsonException)
        {
        }

        return exception.Message;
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
