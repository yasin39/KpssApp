using SQLite;

namespace KpssApp.Models
{
    public class Tree
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed]
        public int FocusSessionId { get; set; }

        public DateTime PlantedAtUtc { get; set; }

        public string Species { get; set; }
    }
}