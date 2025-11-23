using System.Collections.Generic;
using System.Threading.Tasks;
using SQLite;
using Galatasaray.Models;

namespace Galatasaray.Data
{
    public class SensorDatabase
    {
        private readonly SQLiteAsyncConnection _database;

        public SensorDatabase(string dbPath)
        {
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<SensorReading>().Wait();
        }

        public Task<int> SaveReadingAsync(SensorReading reading)
        {
            return _database.InsertAsync(reading);
        }

        public Task<List<SensorReading>> GetReadingsAsync()
        {
            return _database.Table<SensorReading>()
                            .OrderBy(r => r.Timestamp)
                            .ToListAsync();
        }

        public Task<List<SensorReading>> GetLastReadingsAsync(int count)
        {
            return _database.Table<SensorReading>()
                            .OrderByDescending(r => r.Timestamp)
                            .Take(count)
                            .ToListAsync();
        }
    }
}
