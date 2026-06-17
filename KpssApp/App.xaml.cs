using KpssApp.Services;

namespace KpssApp
{
    public partial class App : Application
    {
        private readonly IPomodoroService _pomodoroService;

        public App(IPomodoroService pomodoroService)
        {
            InitializeComponent();
            _pomodoroService = pomodoroService;
        }

        protected override Window CreateWindow(IActivationState activationState)
        {
            var window = new Window(new AppShell());

            window.Stopped += OnWindowStopped;

            return window;
        }

        private async void OnWindowStopped(object sender, EventArgs e)
        {
            await _pomodoroService.MarkInterruptedAsync();
        }
    }
}