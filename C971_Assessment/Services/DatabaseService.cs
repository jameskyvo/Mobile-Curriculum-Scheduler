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

    internal async Task PopulateTerms()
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

    internal async Task<List<Course>> PopulateCourses()
    {
        List<Course> courses = new List<Course>
        {
            // Term 1
            new Course { Name = "C# Fundamentals", AnticipatedStart = DateTime.UtcNow.ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(30).ToShortDateString(), CourseStatus = Status.Active, OptionalNotes = "Intro to C#", DueDate = DateTime.UtcNow.AddDays(25).ToShortDateString(), InstructorId = 1, TermId = 1 },
            new Course { Name = "Database Design", AnticipatedStart = DateTime.UtcNow.ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(30).ToShortDateString(), CourseStatus = Status.Active, OptionalNotes = "ER diagrams and normalization", DueDate = DateTime.UtcNow.AddDays(28).ToShortDateString(), InstructorId = 2, TermId = 1 },
            new Course { Name = "Web Development Basics", AnticipatedStart = DateTime.UtcNow.ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(30).ToShortDateString(), CourseStatus = Status.Completed, OptionalNotes = "HTML/CSS fundamentals", DueDate = DateTime.UtcNow.AddDays(20).ToShortDateString(), InstructorId = 3, TermId = 1 },
            new Course { Name = "Software Engineering", AnticipatedStart = DateTime.UtcNow.ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(30).ToShortDateString(), CourseStatus = Status.Inactive, OptionalNotes = "Agile and SDLC", DueDate = DateTime.UtcNow.AddDays(30).ToShortDateString(), InstructorId = 4, TermId = 1 },
            new Course { Name = "Discrete Mathematics", AnticipatedStart = DateTime.UtcNow.ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(30).ToShortDateString(), CourseStatus = Status.Completed, OptionalNotes = "Logic and proofs", DueDate = DateTime.UtcNow.AddDays(27).ToShortDateString(), InstructorId = 5, TermId = 1 },
            new Course { Name = "IT Foundations", AnticipatedStart = DateTime.UtcNow.ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(30).ToShortDateString(), CourseStatus = Status.Active, OptionalNotes = "Core IT concepts", DueDate = DateTime.UtcNow.AddDays(29).ToShortDateString(), InstructorId = 6, TermId = 1 },

            // Term 2
            new Course { Name = "Advanced C#", AnticipatedStart = DateTime.UtcNow.AddDays(30).ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(60).ToShortDateString(), CourseStatus = Status.Active, OptionalNotes = "LINQ and async/await", DueDate = DateTime.UtcNow.AddDays(55).ToShortDateString(), InstructorId = 7, TermId = 2 },
            new Course { Name = "Mobile App Development", AnticipatedStart = DateTime.UtcNow.AddDays(30).ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(60).ToShortDateString(), CourseStatus = Status.Active, OptionalNotes = "MAUI project", DueDate = DateTime.UtcNow.AddDays(58).ToShortDateString(), InstructorId = 8, TermId = 2 },
            new Course { Name = "Data Structures", AnticipatedStart = DateTime.UtcNow.AddDays(30).ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(60).ToShortDateString(), CourseStatus = Status.Completed, OptionalNotes = "Lists, stacks, queues", DueDate = DateTime.UtcNow.AddDays(50).ToShortDateString(), InstructorId = 9, TermId = 2 },
            new Course { Name = "Computer Architecture", AnticipatedStart = DateTime.UtcNow.AddDays(30).ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(60).ToShortDateString(), CourseStatus = Status.Inactive, OptionalNotes = "CPU and memory", DueDate = DateTime.UtcNow.AddDays(60).ToShortDateString(), InstructorId = 10, TermId = 2 },
            new Course { Name = "Cloud Fundamentals", AnticipatedStart = DateTime.UtcNow.AddDays(30).ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(60).ToShortDateString(), CourseStatus = Status.Active, OptionalNotes = "Azure basics", DueDate = DateTime.UtcNow.AddDays(57).ToShortDateString(), InstructorId = 11, TermId = 2 },
            new Course { Name = "Networking Basics", AnticipatedStart = DateTime.UtcNow.AddDays(30).ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(60).ToShortDateString(), CourseStatus = Status.Completed, OptionalNotes = "OSI model", DueDate = DateTime.UtcNow.AddDays(52).ToShortDateString(), InstructorId = 12, TermId = 2 },

            // Term 3
            new Course { Name = "Algorithms", AnticipatedStart = DateTime.UtcNow.AddDays(60).ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(90).ToShortDateString(), CourseStatus = Status.Active, OptionalNotes = "Sorting and searching", DueDate = DateTime.UtcNow.AddDays(85).ToShortDateString(), InstructorId = 13, TermId = 3 },
            new Course { Name = "Cybersecurity Principles", AnticipatedStart = DateTime.UtcNow.AddDays(60).ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(90).ToShortDateString(), CourseStatus = Status.Active, OptionalNotes = "Security best practices", DueDate = DateTime.UtcNow.AddDays(88).ToShortDateString(), InstructorId = 14, TermId = 3 },
            new Course { Name = "DevOps Practices", AnticipatedStart = DateTime.UtcNow.AddDays(60).ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(90).ToShortDateString(), CourseStatus = Status.Completed, OptionalNotes = "CI/CD pipelines", DueDate = DateTime.UtcNow.AddDays(80).ToShortDateString(), InstructorId = 15, TermId = 3 },
            new Course { Name = "Artificial Intelligence Intro", AnticipatedStart = DateTime.UtcNow.AddDays(60).ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(90).ToShortDateString(), CourseStatus = Status.Inactive, OptionalNotes = "ML basics", DueDate = DateTime.UtcNow.AddDays(90).ToShortDateString(), InstructorId = 16, TermId = 3 },
            new Course { Name = "Capstone Project I", AnticipatedStart = DateTime.UtcNow.AddDays(60).ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(90).ToShortDateString(), CourseStatus = Status.Active, OptionalNotes = "Initial planning phase", DueDate = DateTime.UtcNow.AddDays(89).ToShortDateString(), InstructorId = 17, TermId = 3 },
            new Course { Name = "Technical Writing", AnticipatedStart = DateTime.UtcNow.AddDays(60).ToShortDateString(), AnticipatedEnd = DateTime.UtcNow.AddDays(90).ToShortDateString(), CourseStatus = Status.Completed, OptionalNotes = "Documentation skills", DueDate = DateTime.UtcNow.AddDays(82).ToShortDateString(), InstructorId = 18, TermId = 3 },
        };
        foreach (Course course in courses)
        {
            await AddAsync(course);
        }

        return courses;
    }

    internal async Task PopulateAssessments(List<Course> courses)
    {
        foreach (Course course in courses)
        {
            var assementPerformance = new Assessment { Name = $"{course.Name} PA", CourseId = course.Id, Start = course.AnticipatedStart, End = course.AnticipatedEnd, Type = AssessmentType.Performance, MinutesBeforeNotification = 30 };
            var assementObjective = new Assessment { Name = $"{course.Name} OA", CourseId = course.Id, Start = course.AnticipatedStart, End = course.AnticipatedEnd, Type = AssessmentType.Objective, MinutesBeforeNotification = 30 };

            await AddAsync(assementPerformance);
            await AddAsync(assementObjective);
        }
    }
}