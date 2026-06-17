using KpssApp.Data;
using KpssApp.Models;
using SQLite;

namespace KpssApp.Services
{
    public class DatabaseService : IDatabaseService
    {
        private SQLiteAsyncConnection _connection;

        public async Task<SQLiteAsyncConnection> GetConnectionAsync()
        {
            if (_connection is not null)
            {
                return _connection;
            }

            _connection = new SQLiteAsyncConnection(DatabaseConstants.DatabasePath, DatabaseConstants.Flags);

            await CreateTablesAsync();

            return _connection;
        }

        private async Task CreateTablesAsync()
        {
            // Her modül kendi tablosunu burada kaydedecek:
            // Faz 1:
            await _connection.CreateTableAsync<FocusSession>();
            await _connection.CreateTableAsync<Tree>();
            // Faz 2: await _connection.CreateTableAsync<RoutineGoal>();
            // Faz 3: await _connection.CreateTableAsync<MistakeEntry>();
            // Faz 4: await _connection.CreateTableAsync<Flashcard>();
        }
    }
}