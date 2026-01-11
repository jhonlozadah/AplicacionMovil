using MindCare.Models;
using SQLite;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MindCare.Services
{
    public class ChatDatabase
    {
        private readonly SQLiteAsyncConnection _database;

        public ChatDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<ChatMessage>().Wait();
            _database.CreateTableAsync<UserChatStatus>().Wait();
            _database.CreateTableAsync<UserChatStats>().Wait();

        }

        public Task<List<ChatMessage>> GetMessagesByUserAsync(string username) =>
            _database.Table<ChatMessage>()
                     .Where(m => m.Username == username)
                     .OrderBy(m => m.Timestamp)
                     .ToListAsync();

        public Task<int> SaveMessageAsync(ChatMessage message) =>
            _database.InsertAsync(message);

        public Task<int> DeleteAllMessagesAsync(string username) =>
            _database.ExecuteAsync("DELETE FROM ChatMessage WHERE Username = ?", username);
        public Task<int> DeleteMessagesByUserAsync(string username)
        {
            return _database.Table<ChatMessage>()
                .Where(m => m.Username == username)
                .DeleteAsync();
        }
        public Task<UserChatStatus> GetChatStatusAsync(string username) =>
    _database.Table<UserChatStatus>()
             .Where(s => s.Username == username)
             .FirstOrDefaultAsync();

        public Task<int> SaveChatStatusAsync(UserChatStatus status) =>
            _database.InsertOrReplaceAsync(status);

        public Task<int> SaveStatsAsync(UserChatStats stats) =>
    _database.InsertOrReplaceAsync(stats);

        public Task<UserChatStats> GetStatsByUserAsync(string username) =>
            _database.Table<UserChatStats>()
                     .Where(s => s.Username == username)
                     .FirstOrDefaultAsync();
    }
}
