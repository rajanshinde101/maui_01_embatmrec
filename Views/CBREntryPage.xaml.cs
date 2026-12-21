using System.Globalization;
using System.Text.Json;
using EmberATMReconMobile.Models;
using EmberATMReconMobile.Services;

namespace EmberATMReconMobile.Views;


public partial class CBREntryPage : ContentPage
{
	private readonly ApiService _apiService;
	private readonly AppErrorHandler _errorHandler;

	private CancellationTokenSource? _searchCts;
	private bool _terminalSelected;
	private bool _isFetching;
	private bool _settingTerminalSelection;

	public CBREntryPage(ApiService apiService, AppErrorHandler errorHandler)
	{
		InitializeComponent();
		_apiService = apiService;
		_errorHandler = errorHandler;
	}

	private async void OnTerminalIdTextChanged(object sender, TextChangedEventArgs e)
	{
		if (_settingTerminalSelection)
			return;

		_searchCts?.Cancel();

		_terminalSelected = false;
		FetchButton.IsEnabled = false;

		string prefix = e.NewTextValue?.Trim() ?? "";

		if (prefix.Length < 4)
		{
			TerminalSuggestions.IsVisible = false;
			TerminalSearchLoader.IsVisible = false;
			TerminalSearchLoader.IsRunning = false;
			return;
		}

		var cts = new CancellationTokenSource();
		_searchCts = cts;

		try
		{
			// Wait until user pauses typing
			await Task.Delay(400, cts.Token);

			TerminalSearchLoader.IsVisible = true;
			TerminalSearchLoader.IsRunning = true;

			List<string> terminals =
				await _apiService.SearchTerminalIDsAsync(prefix);

			// Ignore outdated results
			if (cts.IsCancellationRequested)
				return;

			TerminalSuggestions.ItemsSource = terminals;

			TerminalSuggestions.IsVisible =
				terminals.Count > 0;
		}
		catch (OperationCanceledException)
		{
			// User continued typing
		}
		catch (Exception ex)
		{
			//Serilog.Log.Error(ex, "Terminal ID search failed");
			await _errorHandler.HandleAsync(ex);

			if (!cts.IsCancellationRequested)
				TerminalSuggestions.IsVisible = false;
		}
		finally
		{
			if (ReferenceEquals(_searchCts, cts))
			{
				TerminalSearchLoader.IsRunning = false;
				TerminalSearchLoader.IsVisible = false;
			}
		}
	}

	private void OnTerminalSelected(object sender, SelectionChangedEventArgs e)
	{
		if (e.CurrentSelection.FirstOrDefault()
			is not string terminalId)
			return;

		_searchCts?.Cancel();

		_settingTerminalSelection = true;
		TerminalIdEntry.Text = terminalId;
		_settingTerminalSelection = false;

		_terminalSelected = true;

		TerminalSuggestions.IsVisible = false;
		FetchButton.IsEnabled = true;
		TerminalSuggestions.SelectedItem = null;
	}

	private async void OnFetchClicked(
	object sender,
	EventArgs e)
	{
		
		if (_isFetching || !_terminalSelected)
			return;

		string terminalId =
			TerminalIdEntry.Text?.Trim() ?? "";

		if (string.IsNullOrWhiteSpace(terminalId))
			return;

		_isFetching = true;
		FetchButton.IsEnabled = false;

		try
		{
			AtmDetails? atm =
				await _apiService.GetCbrentryAtmIDAsync(
					terminalId);

			if (atm == null)
			{
				await DisplayAlertAsync(
					"Not Found",
					"No ATM details found.",
					"OK");

				return;
			}

			// Populate ATM details
			AtmAddressLabel.Text = atm.ADDRESS;
			GlAccountLabel.Text = atm.GLACCNO;
			BalanceLabel.Text = atm.BALANCE;
			CashLoadTypeLabel.Text = atm.ATMCASHLOADTYPE;
			LastCutoffLabel.Text = atm.LASTCUTOFFDATE;

			Serilog.Log.Information(
				"ATM details fetched successfully");
		}
		catch (Exception ex)
		{
			Serilog.Log.Error(
				ex,
				"Error fetching ATM details");
			    await _errorHandler.HandleAsync(ex);

			await DisplayAlertAsync(
				"Error",
				ex.Message,
				"OK");
		}
		finally
		{
			_isFetching = false;
			FetchButton.IsEnabled = _terminalSelected;
		}
	}


	private async void OnBackClicked(
		object sender,
		EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}

	private async void OnSaveClicked(
		object sender,
		EventArgs e)
	{
		await Shell.Current.GoToAsync("..");
	}
}