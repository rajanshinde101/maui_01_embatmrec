using System.Text.Json;
using EmberATMReconMobile.Models;
using Microsoft.Maui.Storage;

namespace EmberATMReconMobile.Services;

public class UserSessionService
{
    private const string SessionKey = "user_session";

    private UserSession? _currentSession;

    public async Task SaveSessionAsync(UserSession session)
    {
        string json = JsonSerializer.Serialize(session);

        await SecureStorage.Default.SetAsync(
            SessionKey,
            json);

        _currentSession = session;
    }

    public async Task<UserSession?> GetSessionAsync()
    {
        if (_currentSession != null)
            return _currentSession;

        try
        {
            string? json =
                await SecureStorage.Default.GetAsync(SessionKey);

            if (string.IsNullOrWhiteSpace(json))
                return null;

            _currentSession =
                JsonSerializer.Deserialize<UserSession>(json);

            return _currentSession;
        }
        catch
        {
            SecureStorage.Default.Remove(SessionKey);
            return null;
        }
    }

    public async Task<string?> GetUserIdAsync()
    {
        var session = await GetSessionAsync();
        return session?.UserID;
    }

    public async Task<string?> GetSessionIdAsync()
    {
        var session = await GetSessionAsync();
        return session?.SessionID;
    }

    public async Task<string?> GetUserNameAsync()
    {
        var session = await GetSessionAsync();
        return session?.UserName;
    }

    public void ClearSession()
    {
        _currentSession = null;
        SecureStorage.Default.Remove(SessionKey);
    }
}