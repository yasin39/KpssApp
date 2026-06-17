using KpssApp.ViewModels;

namespace KpssApp.Views;

public partial class ForestPage : ContentPage
{
    private readonly ForestViewModel _viewModel;
    private readonly WeeklyBarDrawable _chartDrawable;

    public ForestPage(ForestViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;

        _chartDrawable = new WeeklyBarDrawable();
        WeeklyChartView.Drawable = _chartDrawable;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.LoadAsync();

        _chartDrawable.Minutes = _viewModel.WeeklyMinutes;
        _chartDrawable.Labels = _viewModel.WeeklyLabels;
        WeeklyChartView.Invalidate();
    }
}