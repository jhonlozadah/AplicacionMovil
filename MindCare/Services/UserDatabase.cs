using MindCare.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace MindCare.Services
{
    public class UserDatabase
    {
        private static UserDatabase _instancia;
        private static readonly object _locker = new object();
        private static bool _initialized = false;

        private readonly SQLiteAsyncConnection _database;

        private UserDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
        }

        public static async Task<UserDatabase> Inicializar()
        {
            if (_instancia == null)
            {
                lock (_locker)
                {
                    if (_instancia == null)
                    {
                        string dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MindCare.db3");
                        _instancia = new UserDatabase(dbPath);
                    }
                }
            }

            if (!_initialized)
            {
                await _instancia._database.CreateTableAsync<User>();
                _initialized = true;
            }

            return _instancia;
        }

        public Task<int> SaveUserAsync(User user) =>
            _database.InsertAsync(user);

        public Task<User> GetUserAsync(string username, string password) =>
            _database.Table<User>()
                     .Where(u => u.Username == username && u.Password == password)
                     .FirstOrDefaultAsync();

        public Task<User> GetUserByEmailAsync(string email) =>
            _database.Table<User>()
                     .Where(u => u.Email == email)
                     .FirstOrDefaultAsync();

        public Task<int> UpdateUserAsync(User user) =>
            _database.UpdateAsync(user);

        public Task<User> ObtenerUsuarioPorUsernameAsync(string username) =>
            _database.Table<User>()
                     .Where(u => u.Username == username)
                     .FirstOrDefaultAsync();
        public Task<int> DeleteAllUsersAsync()
        {
            return _database.DeleteAllAsync<User>();
        }
        public Task<List<User>> GetAllUsersAsync()
        {
            return _database.Table<User>().ToListAsync();
        }


    }
}
