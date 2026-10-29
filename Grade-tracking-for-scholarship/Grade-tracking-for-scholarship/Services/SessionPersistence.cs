using System.Text.Json;
using Supabase.Gotrue;
using Supabase.Gotrue.Interfaces;

namespace Grade_tracking_for_scholarship.Services;

public class SessionPersistence : IGotrueSessionPersistence<Session>
{
    private const string SessionKey = "supabase_session";

    public void SaveSession(Session session)
    {
        var json = JsonSerializer.Serialize(session);
        Task.Run(() => SecureStorage.Default.SetAsync(SessionKey, json));
    }

    public Session? LoadSession()
    {
        try
        {
            var json = Task.Run(() => SecureStorage.Default.GetAsync(SessionKey)).Result;
            return string.IsNullOrEmpty(json)
                ? null
                : JsonSerializer.Deserialize<Session>(json);
        }
        catch
        {
            return null;
        }
    }

    public void DestroySession()
    {
        SecureStorage.Default.Remove(SessionKey);
    }
}