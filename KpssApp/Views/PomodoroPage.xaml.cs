using KpssApp.ViewModels;
using System.ComponentModel;

namespace KpssApp.Views;

public partial class PomodoroPage : ContentPage
{
    private readonly PomodoroViewModel _viewModel;
    private readonly SaplingDrawable _drawable;
    private readonly IDispatcherTimer _frameTimer;

    public PomodoroPage(PomodoroViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;

        _drawable = new SaplingDrawable();
        SaplingView.Drawable = _drawable;

        _frameTimer = Dispatcher.CreateTimer();
        _frameTimer.Interval = TimeSpan.FromMilliseconds(16);
        _frameTimer.Tick += OnFrameTick;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        _viewModel.PropertyChanged += OnViewModelPropertyChanged;
        _viewModel.WitherRequested += OnWitherRequested;

        _drawable.TargetProgress = (float)_viewModel.Progress;
        SaplingView.Invalidate();
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        _viewModel.PropertyChanged -= OnViewModelPropertyChanged;
        _viewModel.WitherRequested -= OnWitherRequested;

        _frameTimer.Stop();
    }

    private void OnViewModelPropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PomodoroViewModel.IsRunning))
        {
            if (_viewModel.IsRunning)
            {
                _drawable.Reset();
                StartFrameLoop();
            }

            return;
        }

        if (e.PropertyName == nameof(PomodoroViewModel.Progress))
        {
            _drawable.TargetProgress = (float)_viewModel.Progress;
            StartFrameLoop();
        }
    }

    private void OnWitherRequested(object sender, EventArgs e)
    {
        _drawable.StartWither();
        StartFrameLoop();
    }

    private void StartFrameLoop()
    {
        if (!_frameTimer.IsRunning)
        {
            _frameTimer.Start();
        }
    }

    private void OnFrameTick(object sender, EventArgs e)
    {
        _drawable.Advance(0.016f);
        SaplingView.Invalidate();

        if (!_drawable.IsAnimating)
        {
            _frameTimer.Stop();
        }
    }
}