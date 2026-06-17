using SQLite;

namespace KpssApp.Services
{
    public interface IDatabaseService
    {
        Task<SQLiteAsyncConnection> GetConnectionAsync();
    }
}