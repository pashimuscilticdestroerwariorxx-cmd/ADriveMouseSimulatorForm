using ADriveMouseSimulatorForm.App.Interfaces;
using ADriveMouseSimulatorForm.App.Models;
using SQLite;
using System.Diagnostics;
using System.Linq.Expressions;

namespace ADriveMouseSimulatorForm.App.Services
{
    internal class ADriveDB
    {
        public readonly SQLiteAsyncConnection Database;
        public ADriveDB(string connectionString)
        {
            Database = new SQLiteAsyncConnection(connectionString, false);
            InitTables();
        }

        private void InitTables()
        {
            Database.CreateTableAsync<Ticket>().Wait();
        }

        [DebuggerStepThrough]
        public Task<int> InsertAsync<T>(T item) => Database.InsertAsync(item);

        [DebuggerStepThrough]
        public Task<int> UpdateAsync<T>(T item) => Database.UpdateAsync(item);

        [DebuggerStepThrough]
        public Task<int> DeleteAsync<T>(T item) => Database.DeleteAsync(item);

        public Task<T> GetRecordByIdAsync<T>(int id) where T : class, IEntity, new() => Database.Table<T>().Where(x => x.Id == id).FirstOrDefaultAsync();

        public Task<List<T>> GetAllRecordsAsync<T>() where T : class, new() => Database.Table<T>().ToListAsync();

        public Task<int> ExecuteAsync(string query, params object[] args) => Database.ExecuteAsync(query, args);

        public Task<List<T>> QueryAsync<T>(string query, params object[] args) where T : class, new() => Database.QueryAsync<T>(query, args);

        public Task<List<T>> SelectWhere<T>(Expression<Func<T, bool>> predicate) where T : class, new() => Database.Table<T>().Where(predicate).ToListAsync();
    }
}
