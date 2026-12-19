using System.Diagnostics;
using EmberATMReconMobile.Services;

using Log = Serilog.Log;

namespace EmberATMReconMobile.Views;

public partial class HomePage : ContentPage
{
	private readonly ApiService _apiService;
	private bool _isAtmListLoading = false;
	private readonly AppErrorHandler _errorHandler;
	private readonly TokenService _tokenService;

	public HomePage(ApiService apiService, AppErrorHandler errorHandler, TokenService tokenService)
	{
		InitializeComponent();

		_apiService = apiService;
		_errorHandler = errorHandler;
		_tokenService = tokenService;
	}



	private async void OnGetAtmListClicked(
	object sender,
	TappedEventArgs e)
	{
		// Prevent multiple clicks
		if (_isAtmListLoading)
			return;

		_isAtmListLoading = true;

		try
		{
			// Disable tile
			AtmListTile.IsEnabled = false;

			// Show loading indicator
			AtmListLoader.IsVisible = true;
			AtmListLoader.IsRunning = true;

			// Reduce opacity to indicate disabled state
			AtmListTile.Opacity = 0.5;

			Serilog.Log.Information(
				"Fetching ATM list");

			// TEMPORARY TEST ONLY
			// Remove after testing
			_tokenService.ClearTokens();

			// Call API
			string response =
				await _apiService.GetCbrentryAtmListAsync();

			System.Diagnostics.Debug.WriteLine(
				"ATM List API completed successfully");

			await DisplayAlertAsync(
				"Success",
				"ATM list received successfully.",
				"OK");
		}
		catch (Exception ex)
		{
			Serilog.Log.Error(
				ex,
				"Error fetching ATM list");
			await _errorHandler.HandleAsync(ex);

			// await DisplayAlertAsync(
			// 	"Error",
			// 	ex.Message,
			// 	"OK");
		}
		finally
		{
			// Enable tile again
			AtmListTile.IsEnabled = true;

			// Hide loading indicator
			AtmListLoader.IsRunning = false;
			AtmListLoader.IsVisible = false;

			// Restore opacity
			AtmListTile.Opacity = 1;

			_isAtmListLoading = false;
		}
	}

	private async void OnDashboardClicked(
	object sender,
	TappedEventArgs e)
	{
		await Shell.Current.GoToAsync(
			nameof(DashboardChart));
	}

	private async void OnCbrEntryClicked(
	object sender,
	TappedEventArgs e)
	{
		await Shell.Current.GoToAsync(
			nameof(CBREntryPage));
	}
}