using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;

namespace C971_Assessment.Services;

public class DatabaseService
{
    public required SQLiteAsyncConnection _dbConnection;

    public async Task Init() // What does task mean?
    {
        if (_dbConnection != null)
        {
            return;
        }

        // debug for desktop db
        string databasePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "c971.db");
        // string databasePath = Path.Combine(FileSystem.AppDataDirectory, "c971.db");

        _dbConnection = new SQLiteAsyncConnection(databasePath);

        await _dbConnection.CreateTableAsync<Instructor>();
        await _dbConnection.CreateTableAsync<Assessment>();
        await _dbConnection.CreateTableAsync<Course>();
        await _dbConnection.CreateTableAsync<Term>();
    }

    public async Task<int> AddAsync<T>(T item) where T : class, new()
    {
        await Init();
        return await _dbConnection.InsertAsync(item);
    }

    public async Task<List<T>> GetAllAsync<T>() where T : class, new()
    {
        await Init();
        return await _dbConnection.Table<T>().ToListAsync();
    }

    public async Task<int> UpdateAsync<T>(T item) where T : class, new()
    {
        await Init();
        return await _dbConnection.UpdateAsync(item);
    }

    public async Task<int> DeleteAsync<T>(T item) where T : class, new()
    {
        await Init();
        return await _dbConnection.DeleteAsync(item);
    }
}
