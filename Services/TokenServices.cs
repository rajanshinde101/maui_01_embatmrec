using Microsoft.Maui.Storage;

namespace EmberATMReconMobile.Services;

public class TokenService
{
    private const string AccessTokenKey = "access_token";
    private const string RefreshTokenKey = "refresh_token";

    // Save both tokens
    public async Task SaveTokensAsync(
        string accessToken,
        string refreshToken)
    {
        await SecureStorage.Default.SetAsync(
            AccessTokenKey,
            accessToken);

        await SecureStorage.Default.SetAsync(
            RefreshTokenKey,
            refreshToken);
    }

    // Retrieve Access Token
    public async Task<string?> GetAccessTokenAsync()
    {
        try
        {
            return await SecureStorage.Default.GetAsync(
                AccessTokenKey);
        }
        catch
        {
            SecureStorage.Default.Remove(AccessTokenKey);
            return null;
        }
    }

    // Retrieve Refresh Token
    public async Task<string?> GetRefreshTokenAsync()
    {
        try
        {
            return await SecureStorage.Default.GetAsync(
                RefreshTokenKey);
        }
        catch
        {
            SecureStorage.Default.Remove(RefreshTokenKey);
            return null;
        }
    }

    // Remove tokens during logout
    public void ClearTokens()
    {
        SecureStorage.Default.Remove(AccessTokenKey);
        SecureStorage.Default.Remove(RefreshTokenKey);
    }
}