using System.Collections.ObjectModel;
using EmberATMReconMobile.Models;
using EmberATMReconMobile.Services;
using Microcharts;
using SkiaSharp;

using Log = Serilog.Log;

namespace EmberATMReconMobile.Views;

public partial class DashboardChart : ContentPage
{
    private readonly ApiService _apiService;
    private readonly AppErrorHandler _errorHandler;

    private bool _initialLoaded;

    public ObservableCollection<DashboardChartItem>
        DashboardCharts
    { get; } = new();

    public DashboardChart(
        ApiService apiService,
        AppErrorHandler errorHandler)
    {
        InitializeComponent();

        _apiService = apiService;
        _errorHandler = errorHandler;

        InitializeCharts();

        ChartsCarousel.ItemsSource = DashboardCharts;
    }

    private void InitializeCharts()
    {
        DashboardCharts.Add(new DashboardChartItem
        {
            ChartNo = 1,
            Title = "ATM Ageing Analysis"
        });

        DashboardCharts.Add(new DashboardChartItem
        {
            ChartNo = 2,
            Title = "Pie Chart"
        });

        DashboardCharts.Add(new DashboardChartItem
        {
            ChartNo = 3,
            Title = "Line Chart"
        });
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_initialLoaded)
        {
            _initialLoaded = true;

            await LoadChartAsync(DashboardCharts[0]);
        }
    }

    // =========================================
    // LOAD CHART
    // =========================================

    private async Task LoadChartAsync(
        DashboardChartItem chartItem)
    {
        if (chartItem.IsLoading)
            return;

        chartItem.IsLoading = true;

        try
        {
            switch (chartItem.ChartNo)
            {
                case 1:
                    await LoadBarChartAsync(chartItem);
                    break;

                case 2:
                    // Pie chart API will be added later.
                    break;

                case 3:
                    // Line chart API will be added later.
                    break;
            }
        }
        catch (Exception ex)
        {
            await _errorHandler.HandleAsync(ex);
        }
        finally
        {
            chartItem.IsLoading = false;
        }
    }

    // =========================================
    // BAR CHART
    // =========================================

    private async Task LoadBarChartAsync(
        DashboardChartItem chartItem)
    {
        Log.Information("Loading ATM ageing bar chart");

        List<Chart1BarChart> data =
            await _apiService.GetChart1BarChartDataAsync(1);

        if (data.Count == 0)
        {
            chartItem.Chart = null;
            return;
        }

        var bankEntries = data.Select(item =>
            new ChartEntry((float)item.BANKMANAGED)
            {
                Label = item.AGE,
                ValueLabel = item.BANKMANAGED.ToString("N0"),
                Color = SKColor.Parse("#512DA8")
            }).ToArray();

        var vendorEntries = data.Select(item =>
            new ChartEntry((float)item.VENDORMANAGED)
            {
                Label = item.AGE,
                ValueLabel = item.VENDORMANAGED.ToString("N0"),
                Color = SKColor.Parse("#C13C9B")
            }).ToArray();

        var bankSeries = new ChartSerie
        {
            Name = "Bank Managed",
            Color = SKColor.Parse("#512DA8"),
            Entries = bankEntries
        };

        var vendorSeries = new ChartSerie
        {
            Name = "Vendor Managed",
            Color = SKColor.Parse("#C13C9B"),
            Entries = vendorEntries
        };

        chartItem.Chart = new BarChart
        {
            Series = new List<ChartSerie>
            {
                bankSeries,
                vendorSeries
            },

            BackgroundColor = SKColors.White,
            LabelTextSize = 32,
            ShowYAxisLines = true,
            ShowYAxisText = true
        };

        Log.Information(
            "ATM ageing chart loaded successfully");
    }

    // =========================================
    // REFRESH CHART
    // =========================================

    private async void OnRefreshChartClicked(
        object sender,
        EventArgs e)
    {
        if (sender is not Button button)
            return;

        if (button.BindingContext
            is not DashboardChartItem chartItem)
            return;

        await LoadChartAsync(chartItem);
    }

    private async void OnBackClicked(
    object sender,
    TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}