using System.Diagnostics;
using EmberATMReconMobile.Views;

using Log = Serilog.Log;

namespace EmberATMReconMobile.Services;

public class AppErrorHandler
{
    private readonly TokenService _tokenService;
    private readonly UserSessionService _sessionService;

    private readonly SemaphoreSlim _logoutLock = new(1, 1);

    public AppErrorHandler(
        TokenService tokenService,
        UserSessionService sessionService)
    {
        _tokenService = tokenService;
        _sessionService = sessionService;
    }

    public async Task HandleAsync(Exception ex)
    {
        if (ex is AuthenticationException)
        {
            await HandleAuthenticationFailureAsync();
            return;
        }
        Debug.WriteLine("TEST DEBUG MESSAGE");
        Console.WriteLine($"Application error: {ex.ToString()}");
        Log.Error(ex.ToString(), "Application error");
        Debug.WriteLine(ex.ToString()); 
        
        await MainThread.InvokeOnMainThreadAsync(async () =>
        {
            var page = Shell.Current?.CurrentPage;

            if (page != null)
            {
                await page.DisplayAlertAsync(
                    "Error",
                    "Something went wrong. Please try again.",
                    "OK");
            }
        });
    }

    private async Task HandleAuthenticationFailureAsync()
    {
        // Prevent multiple simultaneous redirects
        if (!await _logoutLock.WaitAsync(0))
            return;

        try
        {
            _tokenService.ClearTokens();
            _sessionService.ClearSession();

            Log.Warning("Authentication session expired");

            await MainThread.InvokeOnMainThreadAsync(async () =>
            {
                var shell = Shell.Current;

                if (shell == null)
                    return;

                await shell.CurrentPage.DisplayAlertAsync(
                    "Session Expired",
                    "Your session has expired. Please login again.",
                    "OK");

                await shell.GoToAsync("//LoginPage");
            });
        }
        finally
        {
            _logoutLock.Release();
        }
    }
}