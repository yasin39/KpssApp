using KpssApp.Models;

namespace KpssApp.Services
{
    public class PomodoroService : IPomodoroService
    {
        private readonly IDatabaseService _databaseService;
        private readonly IDispatcherTimer _timer;

        private FocusSession _currentSession;
        private int _plannedSeconds;
        private int _elapsedSeconds;

        public bool IsRunning { get; private set; }

        public int RemainingSeconds { get; private set; }

        public event EventHandler<int> Tick;
        public event EventHandler SessionCompleted;
        public event EventHandler SessionInterrupted;

        public PomodoroService(IDatabaseService databaseService, IDispatcher dispatcher)
        {
            _databaseService = databaseService;

            _timer = dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromSeconds(1);
            _timer.Tick += OnTimerTick;
        }

        public void Start(int plannedSeconds)
        {
            if (IsRunning)
            {
                return;
            }

            _plannedSeconds = plannedSeconds;
            _elapsedSeconds = 0;
            RemainingSeconds = plannedSeconds;

            _currentSession = new FocusSession
            {
                StartTimeUtc = DateTime.UtcNow,
                PlannedSeconds = plannedSeconds
            };

            IsRunning = true;
            _timer.Start();

            Tick?.Invoke(this, RemainingSeconds);
        }

        public async Task CancelAsync()
        {
            if (!IsRunning)
            {
                return;
            }

            await FailSessionAsync();
        }

        public async Task MarkInterruptedAsync()
        {
            if (!IsRunning)
            {
                return;
            }

            await FailSessionAsync();
        }

        /// <summary>
        /// Kaydedilmiş tüm odak oturumlarını döndürür. "Orman" istatistik ekranı,
        /// günlük/haftalık toplamları bu ham liste üzerinden hesaplar.
        /// </summary>
        /// <remarks>
        /// Tarihler veritabanında UTC olarak saklanır; yerel güne göre gruplama
        /// yapan taraf (ViewModel) bunları <see cref="DateTime.ToLocalTime"/> ile çevirmelidir.
        /// </remarks>
        public async Task<List<FocusSession>> GetAllSessionsAsync()
        {
            var connection = await _databaseService.GetConnectionAsync();
            return await connection.Table<FocusSession>().ToListAsync();
        }

        /// <summary>
        /// Ormana dikilmiş tüm ağaçları döndürür. Yalnızca başarıyla tamamlanan
        /// oturumlar bir ağaç oluşturduğundan, bu liste aynı zamanda başarılı oturum sayısıdır.
        /// </summary>
        public async Task<List<Tree>> GetAllTreesAsync()
        {
            var connection = await _databaseService.GetConnectionAsync();
            return await connection.Table<Tree>().ToListAsync();
        }

        private async void OnTimerTick(object sender, EventArgs e)
        {
            _elapsedSeconds++;
            RemainingSeconds = Math.Max(0, _plannedSeconds - _elapsedSeconds);

            Tick?.Invoke(this, RemainingSeconds);

            if (RemainingSeconds <= 0)
            {
                await CompleteSessionAsync();
            }
        }

        private async Task CompleteSessionAsync()
        {
            _timer.Stop();
            IsRunning = false;

            _currentSession.EndTimeUtc = DateTime.UtcNow;
            _currentSession.ActualSeconds = _plannedSeconds;
            _currentSession.IsSuccessful = true;

            var connection = await _databaseService.GetConnectionAsync();
            await connection.InsertAsync(_currentSession);

            var tree = new Tree
            {
                FocusSessionId = _currentSession.Id,
                PlantedAtUtc = DateTime.UtcNow,
                Species = "oak"
            };
            await connection.InsertAsync(tree);

            SessionCompleted?.Invoke(this, EventArgs.Empty);
        }

        private async Task FailSessionAsync()
        {
            _timer.Stop();
            IsRunning = false;

            _currentSession.EndTimeUtc = DateTime.UtcNow;
            _currentSession.ActualSeconds = _elapsedSeconds;
            _currentSession.IsSuccessful = false;

            var connection = await _databaseService.GetConnectionAsync();
            await connection.InsertAsync(_currentSession);

            SessionInterrupted?.Invoke(this, EventArgs.Empty);
        }
    }
}