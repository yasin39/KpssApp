using KpssApp.Models;

namespace KpssApp.Services
{
    public interface IPomodoroService
    {
        bool IsRunning { get; }
        int RemainingSeconds { get; }

        event EventHandler<int> Tick;
        event EventHandler SessionCompleted;
        event EventHandler SessionInterrupted;

        void Start(int plannedSeconds);
        Task CancelAsync();
        Task MarkInterruptedAsync();

        Task<List<FocusSession>> GetAllSessionsAsync();
        Task<List<Tree>> GetAllTreesAsync();
    }
}