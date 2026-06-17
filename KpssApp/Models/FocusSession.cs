using SQLite;

namespace KpssApp.Models
{
    public class FocusSession
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        public DateTime StartTimeUtc { get; set; }

        public DateTime EndTimeUtc { get; set; }

        public int PlannedSeconds { get; set; }

        public int ActualSeconds { get; set; }

        public bool IsSuccessful { get; set; }
    }
}