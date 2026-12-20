using System.Collections.ObjectModel;
using EmberATMReconMobile.Models;
using EmberATMReconMobile.Services;
using Microcharts;
using SkiaSharp;
using System.Globalization;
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

    private DateTime _selectedReconDate = DateTime.Today;

    private bool _barChartLoaded = false;
    private bool _pieChartLoaded = false;
    private bool _lineChartLoaded = false;
    private readonly HashSet<int> _loadedCharts = new();
    private readonly HashSet<int> _loadingCharts = new();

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
            Title = "Recon Stats"
        });

        DashboardCharts.Add(new DashboardChartItem
        {
            ChartNo = 3,
            Title = "Monthly Transaction Volume"
        });
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_initialLoaded)
        {
            _initialLoaded = true;

            await LoadChartAsync(DashboardCharts[0]);
            await LoadChartAsync(DashboardCharts[1]);
            await LoadChartAsync(DashboardCharts[2]);
        }
    }

    private async void ChartCarousel_PositionChanged(
    object sender,
    PositionChangedEventArgs e)
    {
        try
        {
            switch (e.CurrentPosition)
            {
                case 0:
                    if (!_barChartLoaded)
                    {
                        _barChartLoaded = true;
                        await LoadChartAsync(DashboardCharts[0]);
                    }
                    break;

                case 1:
                    if (!_pieChartLoaded)
                    {
                        _pieChartLoaded = true;
                        await LoadChartAsync(DashboardCharts[1]);
                    }
                    break;

                case 2:
                    if (!_lineChartLoaded)
                    {
                        _lineChartLoaded = true;
                        await LoadChartAsync(DashboardCharts[2]);
                    }
                    break;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Chart loading error: {ex.Message}");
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
                    await LoadPieChartAsync(chartItem);
                    break;

                case 3:
                    // Line chart API will be added later.
                    await LoadLineChartAsync(chartItem);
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

    private async Task LoadPieChartAsync(
        DashboardChartItem chartItem)
    {
        Log.Information("Loading ATM ageing bar chart");

        List<Chart2PieChart> data =
            await _apiService.GetChart2PieChartDataAsync(2);

        if (data.Count == 0)
        {
            chartItem.Chart = null;
            return;
        }

        var colors = new Dictionary<string, SKColor>(StringComparer.OrdinalIgnoreCase)
        {
            ["Matched"] = SKColor.Parse("#2E7D32"),
            ["Unmatched"] = SKColor.Parse("#D32F2F"),
            ["Pending Recon"] = SKColor.Parse("#FF9800")
        };

        var entries = data.Select(item =>
            new ChartEntry((float)item.COUNT)
            {
                Label = item.STATUS,
                ValueLabel = item.COUNT.ToString("N0"),
                Color = colors.TryGetValue(
                    item.STATUS,
                    out var color)
                        ? color
                        : SKColor.Parse("#852DBF")
            }).ToArray();

        chartItem.Chart = new PieChart
        {
            Entries = entries,
            BackgroundColor = SKColors.White,
            LabelTextSize = 28
        };

        Log.Information(
            "Poe chart loaded successfully");
    }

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

    private async Task LoadLineChartAsync(
    DashboardChartItem chartItem)
    {
        Log.Information("Loading monthly transaction volume");

        List<Chart3LineChart> data =
            await _apiService.GetChart3LineChartDataAsync(3);

        if (data.Count == 0)
        {
            chartItem.Chart = null;
            return;
        }

        var entries = data.Select(item =>
            new ChartEntry((float)item.TOTALTXNS)
            {
                Label = item.MONTH,
                ValueLabel = item.TOTALTXNS.ToString("N0"),
                Color = SKColor.Parse("#9C27B0"),
                TextColor = SKColors.Black
            }).ToArray();

        chartItem.Chart = new LineChart
        {
            Entries = entries,
            LineMode = LineMode.Straight,
            LineSize = 3,
            PointMode = PointMode.Circle,
            PointSize = 8,
            LabelTextSize = 22,
            BackgroundColor = SKColors.White,
            ShowYAxisLines = true,
            ShowYAxisText = true
        };

        Log.Information(
            "Monthly transaction volume chart loaded successfully");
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


    private async void OnReconDateSelected(
    object sender,
    DateChangedEventArgs e)
    {
        // DatePicker in .NET 10 can return a nullable date
        if (!e.NewDate.HasValue)
            return;

        _selectedReconDate = e.NewDate.Value;

        DashboardChartItem? pieChart =
            DashboardCharts.FirstOrDefault(
                x => x.ChartNo == 2);

        if (pieChart == null)
            return;

        await LoadChartAsync(pieChart);
    }

    private async void OnBackClicked(
    object sender,
    TappedEventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}