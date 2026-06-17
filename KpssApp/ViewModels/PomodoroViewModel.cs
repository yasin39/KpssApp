using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using KpssApp.Services;

namespace KpssApp.ViewModels
{
    public partial class PomodoroViewModel : BaseViewModel
    {
        private const int DefaultDurationSeconds = 5 * 60;

        private readonly IPomodoroService _pomodoroService;

        [ObservableProperty]
        private string timeText = "05:00";

        [ObservableProperty]
        private double progress;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNotRunning))]
        private bool isRunning;

        [ObservableProperty]
        private string statusText = "Odaklanmaya hazır mısın?";

        public bool IsNotRunning => !IsRunning;

        public event EventHandler WitherRequested;

        public PomodoroViewModel(IPomodoroService pomodoroService)
        {
            _pomodoroService = pomodoroService;

            _pomodoroService.Tick += OnTick;
            _pomodoroService.SessionCompleted += OnSessionCompleted;
            _pomodoroService.SessionInterrupted += OnSessionInterrupted;
        }

        [RelayCommand]
        private void Start()
        {
            if (IsRunning)
            {
                return;
            }

            Progress = 0;
            TimeText = FormatTime(DefaultDurationSeconds);

            _pomodoroService.Start(DefaultDurationSeconds);

            IsRunning = true;
            StatusText = "Odaklan. Fidanın büyüyor.";
        }

        [RelayCommand]
        private async Task Cancel()
        {
            if (!IsRunning)
            {
                return;
            }

            await _pomodoroService.CancelAsync();
        }

        [RelayCommand]
        private async Task OpenForest()
        {
            await Shell.Current.GoToAsync("ForestPage");
        }

        private void OnTick(object sender, int remainingSeconds)
        {
            TimeText = FormatTime(remainingSeconds);
            Progress = 1.0 - (remainingSeconds / (double)DefaultDurationSeconds);
        }

        private void OnSessionCompleted(object sender, EventArgs e)
        {
            IsRunning = false;
            StatusText = "Tebrikler! Ormanına bir ağaç eklendi. 🌳";
        }

        private void OnSessionInterrupted(object sender, EventArgs e)
        {
            IsRunning = false;
            Progress = 0;
            TimeText = FormatTime(DefaultDurationSeconds);
            StatusText = "Fidan kurudu. Tekrar deneyelim mi?";

            WitherRequested?.Invoke(this, EventArgs.Empty);
        }

        private string FormatTime(int totalSeconds)
        {
            var minutes = totalSeconds / 60;
            var seconds = totalSeconds % 60;
            return $"{minutes:D2}:{seconds:D2}";
        }
    }
}