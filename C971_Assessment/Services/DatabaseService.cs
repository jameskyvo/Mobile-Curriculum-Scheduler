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

    public async Task<List<Instructor>> PopulateInstructors()
    {
        var instructors = new List<Instructor>
        {
            new Instructor { Name = "John Doe", Email = "jdoe@gmail.com", Phone = "555-555-5555" },
            new Instructor { Name = "Jane Smith", Email = "jsmith@gmail.com", Phone = "555-555-5556" },
            new Instructor { Name = "Michael Johnson", Email = "mjohnson@gmail.com", Phone = "555-555-5557" },
            new Instructor { Name = "Emily Davis", Email = "edavis@gmail.com", Phone = "555-555-5558" },
            new Instructor { Name = "Daniel Brown", Email = "dbrown@gmail.com", Phone = "555-555-5559" },
            new Instructor { Name = "Olivia Wilson", Email = "owilson@gmail.com", Phone = "555-555-5560" },
            new Instructor { Name = "Matthew Taylor", Email = "mtaylor@gmail.com", Phone = "555-555-5561" },
            new Instructor { Name = "Sophia Anderson", Email = "sanderson@gmail.com", Phone = "555-555-5562" },
            new Instructor { Name = "James Thomas", Email = "jthomas@gmail.com", Phone = "555-555-5563" },
            new Instructor { Name = "Isabella Moore", Email = "imoore@gmail.com", Phone = "555-555-5564" },
            new Instructor { Name = "William Martin", Email = "wmartin@gmail.com", Phone = "555-555-5565" },
            new Instructor { Name = "Mia Jackson", Email = "mjackson@gmail.com", Phone = "555-555-5566" },
            new Instructor { Name = "Alexander White", Email = "awhite@gmail.com", Phone = "555-555-5567" },
            new Instructor { Name = "Charlotte Harris", Email = "charris@gmail.com", Phone = "555-555-5568" },
            new Instructor { Name = "Benjamin Clark", Email = "bclark@gmail.com", Phone = "555-555-5569" },
            new Instructor { Name = "Amelia Lewis", Email = "alewis@gmail.com", Phone = "555-555-5570" },
            new Instructor { Name = "Ethan Walker", Email = "ewalker@gmail.com", Phone = "555-555-5571" },
            new Instructor { Name = "Harper Hall", Email = "hhall@gmail.com", Phone = "555-555-5572" }
        };

        foreach (var instructor in instructors)
        {
            await AddAsync(instructor);
        }

        return instructors;
    }

    internal async void PopulateTerms()
    {
        List<Term> terms = new List<Term>
        {
            new Term { Name = "Term 1", Start = DateTime.UtcNow.ToShortDateString(), End = DateTime.UtcNow.AddDays(30).ToShortDateString()},
            new Term { Name = "Term 2", Start = DateTime.UtcNow.AddDays(30).ToShortDateString(), End = DateTime.UtcNow.AddDays(60).ToShortDateString()},
            new Term { Name = "Term 3", Start = DateTime.UtcNow.AddDays(60).ToShortDateString(), End = DateTime.UtcNow.AddDays(90).ToShortDateString()}
        };

        foreach (Term term in terms)
        {
            await AddAsync(term);
        }
    }

    internal void PopulateCourses(List<Instructor> instructors)
    {
        // for i = 1, i < instructors.Length, i++

        // create a course, with the foreign id tied to index

        // return

        // look into pulling values from database instead? :)
    }
}
