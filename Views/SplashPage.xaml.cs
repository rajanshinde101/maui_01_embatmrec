using EmberATMReconMobile.Services;
using System.Diagnostics;

namespace EmberATMReconMobile.Views;

public partial class SplashPage : ContentPage
{
    private bool _navigationStarted = false;

    public SplashPage()
    {
        InitializeComponent();
        SplashAnimation.Source =
            ImageSource.FromStream(() =>
                FileSystem.Current
                    .OpenAppPackageFileAsync(
                        "matchpoint_logo.gif")
                    .GetAwaiter()
                    .GetResult());
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_navigationStarted)
            return;

        _navigationStarted = true;

        try
        {
            Debug.WriteLine("SplashPage displayed");

            // Configurable delay
            await Task.Delay(
                SplashConfiguration.SplashDuration);

            Debug.WriteLine("Splash delay completed");

            // Navigate to LoginPage
            await Shell.Current.GoToAsync("//LoginPage");

            Debug.WriteLine("Navigated to LoginPage");
        }
        catch (Exception ex)
        {
            Debug.WriteLine(
                $"Splash navigation error: {ex}");

            Serilog.Log.Error(
                ex,
                "Splash navigation failed");

            _navigationStarted = false;
        }
    }
}