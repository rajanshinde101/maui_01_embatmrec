using System.ComponentModel;
using System.Runtime.CompilerServices;
using Microcharts;

namespace EmberATMReconMobile.Models;

public class DashboardChartItem : INotifyPropertyChanged
{
    public int ChartNo { get; set; }

    public string Title { get; set; } = "";

    private Chart? _chart;

    public bool ShowDatePicker => ChartNo == 2;

    public Chart? Chart
    {
        get => _chart;

        set
        {
            _chart = value;
            OnPropertyChanged();
        }
    }

    private bool _isLoading;

    public bool IsLoading
    {
        get => _isLoading;

        set
        {
            _isLoading = value;
            OnPropertyChanged();
        }
    }

    public string RefreshText { get; set; } = "Refresh";

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}