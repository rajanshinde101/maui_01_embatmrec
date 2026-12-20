using EmberATMReconMobile.Services;
using System.Diagnostics;

namespace EmberATMReconMobile.Views;

public partial class SplashPage : ContentPage
{
    private bool _navigationStarted = false;
    private bool _isAnimating = false;

    // Splash screen duration in milliseconds
    private const int SplashDuration = 2000;

    public SplashPage()
    {
        InitializeComponent();
    }

    // protected override async void OnAppearing()
    // {
    //     base.OnAppearing();

    //     if (_navigationStarted)
    //         return;

    //     _navigationStarted = true;

    //     await Task.Delay(3000);

    //     await Shell.Current.GoToAsync("//LoginPage");
    // }
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (_navigationStarted)
            return;

        _navigationStarted = true;

        try
        {
            // Initial logo size
            EmberLogo.Scale = 1.0;

            // First Zoom In
            await EmberLogo.ScaleTo(
                1.15, 500, Easing.CubicInOut);

            // First Zoom Out
            await EmberLogo.ScaleTo(
                1.0, 500, Easing.CubicInOut);

            // Second Zoom In
            await EmberLogo.ScaleTo(
                1.15, 500, Easing.CubicInOut);

            // Second Zoom Out
            await EmberLogo.ScaleTo(
                1.0, 500, Easing.CubicInOut);

            // Wait for 1 second
            await Task.Delay(SplashDuration);

            // Navigate to LoginPage
            //await Shell.Current.GoToAsync("//CBREntryPage");
            await Shell.Current.GoToAsync("//LoginPage");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Splash screen error: {ex}");
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _isAnimating = false;
    }

/*    private async Task AnimateLogo()
    {
        while (_isAnimating)
        {
            // Zoom In
            await EmberLogo.ScaleTo(
                1.15,
                700,
                Easing.CubicInOut);

            if (!_isAnimating)
                break;

            // Zoom Out
            await EmberLogo.ScaleTo(
                1.0,
                700,
                Easing.CubicInOut);
        }

        // Reset logo size
        EmberLogo.Scale = 1.0;
    }*/

}