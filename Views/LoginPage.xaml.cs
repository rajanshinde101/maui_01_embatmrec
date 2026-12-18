using System.Text.Json;
using EmberATMReconMobile.Models;
using EmberATMReconMobile.Services;

namespace EmberATMReconMobile.Views;

public partial class LoginPage : ContentPage
{
    private readonly AuthenticationService _authService;
    private readonly TokenService _tokenService;
    private readonly UserSessionService _sessionService;

    public LoginPage(AuthenticationService authService,
                    TokenService tokenService,
                    UserSessionService sessionService)
    {
        InitializeComponent();
        _authService = authService;
        _tokenService = tokenService;
        _sessionService = sessionService;


    }

    private async void OnLoginClicked(
        object sender,
        EventArgs e)
    {
        string userId = UserIdEntry.Text?.Trim() ?? "";
        string password = PasswordEntry.Text ?? "";

        if (string.IsNullOrWhiteSpace(userId))
        {
            MessageLabel.Text = "Please enter User ID.";
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            MessageLabel.Text = "Please enter Password.";
            return;
        }

        try
        {
            LoginButton.IsEnabled = false;
            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;
            MessageLabel.Text = "";

            JsonElement result =
                await _authService.LoginAsync(
                    userId,
                    password);

            // Check API status
            int statusCode = result.GetProperty(
                "statusCode").GetInt32();

            if (statusCode == 200)
            {
                // The "error" property contains JSON
                // with AccessToken and RefreshToken.

                string tokenJson =
                    result.GetProperty("error").GetString() ?? "";

                using JsonDocument tokenDocument =
                    JsonDocument.Parse(tokenJson);

                JsonElement tokenData =
                    tokenDocument.RootElement;

                string accessToken =
                    tokenData.GetProperty(
                        "AccessToken").GetString() ?? "";

                string refreshToken =
                    tokenData.GetProperty(
                        "RefreshToken").GetString() ?? "";

                if (string.IsNullOrWhiteSpace(accessToken))
                {
                    MessageLabel.Text =
                        "Access token not received.";
                    return;
                }

                // Read listOutput JSON string
                string listOutputJson =
                    result.GetProperty("listOutput").GetString() ?? "";

                // Deserialize user information
                var users = JsonSerializer.Deserialize<List<UserSession>>(
                    listOutputJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (users == null || users.Count == 0)
                {
                    MessageLabel.Text =
                        "User information not received.";
                    return;
                }

                UserSession userSession = users[0];

                // Verify login status
                if (userSession.LoginStatus != "Y")
                {
                    MessageLabel.Text =
                        "User login is not active.";
                    return;
                }

                // Save tokens
                await _tokenService.SaveTokensAsync(accessToken, refreshToken);

                // Save user session
                await _sessionService.SaveSessionAsync(
                    userSession);

                // Store tokens securely
                //await SecureStorage.Default.SetAsync(
                //    "access_token",
                //    accessToken);

                //if (!string.IsNullOrWhiteSpace(refreshToken))
                //{
                //    await SecureStorage.Default.SetAsync(
                //        "refresh_token",
                //        refreshToken);
                //}


                // Navigate to Home Page
                await Shell.Current.GoToAsync("//HomePage");
            }
            else
            {
                string message =
                    result.TryGetProperty(
                        "description", out var description)
                    ? description.GetString() ?? "Login failed."
                    : "Login failed.";

                MessageLabel.Text = message;
            }


        }
        catch (Exception ex)
        {
            MessageLabel.Text =
                "Login failed: " + ex.Message;
        }
        finally
        {
            LoginButton.IsEnabled = true;
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
        }
    }
}