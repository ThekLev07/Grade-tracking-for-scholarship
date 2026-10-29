using Newtonsoft.Json;
using Supabase.Gotrue;
using Supabase.Gotrue.Interfaces;

namespace Grade_tracking_for_scholarship.Services;

public class SessionPersistence : IGotrueSessionPersistence<Session>
{
    private const string SessionKey = "supabase_session";

    public void SaveSession(Session session)
    {
        if (session is null || !IsValidJwt(session.AccessToken) || string.IsNullOrWhiteSpace(session.RefreshToken))
        {
            return;
        }

        try
        {
            var json = JsonConvert.SerializeObject(session);
            Preferences.Default.Set(SessionKey, json);
        }
        catch
        {
        }
    }

    public Session? LoadSession()
    {
        try
        {
            SecureStorage.Default.Remove(SessionKey);

            var json = Preferences.Default.Get<string?>(SessionKey, null);
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            var session = JsonConvert.DeserializeObject<Session>(json);

            if (session is null || !IsValidJwt(session.AccessToken) || string.IsNullOrWhiteSpace(session.RefreshToken))
            {
                DestroySession();
                return null;
            }

            return session;
        }
        catch
        {
            DestroySession();
            return null;
        }
    }

    public void DestroySession()
    {
        Preferences.Default.Remove(SessionKey);
        SecureStorage.Default.Remove(SessionKey);
    }

    private static bool IsValidJwt(string? token)
    {
        if (string.IsNullOrWhiteSpace(token)) return false;
        var parts = token.Split('.');
        return parts.Length == 3;
    }
}