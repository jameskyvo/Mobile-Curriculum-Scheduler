using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using C971_Assessment.Services;
namespace C971_Assessment.Services
{
    internal class DatabasePopulator
    {
        private readonly DatabaseService _databaseService;

        public DatabasePopulator(DatabaseService databaseService)
        {
            _databaseService = databaseService;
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
                await _databaseService.AddAsync(instructor);
            }

            return instructors;
        }

        internal async Task PopulateTerms()
        {
            List<Term> terms = new List<Term>
            {
                new Term { Name = "Term 1", Start = DateTime.Now, End = DateTime.Now.AddDays(30)},
                new Term { Name = "Term 2", Start = DateTime.Now.AddDays(30), End = DateTime.Now.AddDays(60)},
                new Term { Name = "Term 3", Start = DateTime.Now.AddDays(60), End = DateTime.Now.AddDays(90)}
            };

            foreach (Term term in terms)
            {
                await _databaseService.AddAsync(term);
            }
        }

        internal async Task<List<Course>> PopulateCourses()
        {
            List<Course> courses = new List<Course>
        {
            // Term 1
            new Course { Name = "C# Fundamentals", AnticipatedStart = DateTime.Now, AnticipatedEnd = DateTime.Now.AddDays(30), CourseStatus = Status.Active, OptionalNotes = "Intro to C#", DueDate = DateTime.Now.AddDays(25), InstructorId = 1, TermId = 1 },
            new Course { Name = "Database Design", AnticipatedStart = DateTime.Now, AnticipatedEnd = DateTime.Now.AddDays(30), CourseStatus = Status.Active, OptionalNotes = "ER diagrams and normalization", DueDate = DateTime.Now.AddDays(28), InstructorId = 2, TermId = 1 },
            new Course { Name = "Web Development Basics", AnticipatedStart = DateTime.Now, AnticipatedEnd = DateTime.Now.AddDays(30), CourseStatus = Status.Completed, OptionalNotes = "HTML/CSS fundamentals", DueDate = DateTime.Now.AddDays(20), InstructorId = 3, TermId = 1 },
            new Course { Name = "Software Engineering", AnticipatedStart = DateTime.Now, AnticipatedEnd = DateTime.Now.AddDays(30), CourseStatus = Status.Inactive, OptionalNotes = "Agile and SDLC", DueDate = DateTime.Now.AddDays(30), InstructorId = 4, TermId = 1 },
            new Course { Name = "Discrete Mathematics", AnticipatedStart = DateTime.Now, AnticipatedEnd = DateTime.Now.AddDays(30), CourseStatus = Status.Completed, OptionalNotes = "Logic and proofs", DueDate = DateTime.Now.AddDays(27), InstructorId = 5, TermId = 1 },
            new Course { Name = "IT Foundations", AnticipatedStart = DateTime.Now, AnticipatedEnd = DateTime.Now.AddDays(30), CourseStatus = Status.Active, OptionalNotes = "Core IT concepts", DueDate = DateTime.Now.AddDays(29), InstructorId = 6, TermId = 1 },

            // Term 2
            new Course { Name = "Advanced C#", AnticipatedStart = DateTime.Now.AddDays(30), AnticipatedEnd = DateTime.Now.AddDays(60), CourseStatus = Status.Active, OptionalNotes = "LINQ and async/await", DueDate = DateTime.Now.AddDays(55), InstructorId = 7, TermId = 2 },
            new Course { Name = "Mobile App Development", AnticipatedStart = DateTime.Now.AddDays(30), AnticipatedEnd = DateTime.Now.AddDays(60), CourseStatus = Status.Active, OptionalNotes = "MAUI project", DueDate = DateTime.Now.AddDays(58), InstructorId = 8, TermId = 2 },
            new Course { Name = "Data Structures", AnticipatedStart = DateTime.Now.AddDays(30), AnticipatedEnd = DateTime.Now.AddDays(60), CourseStatus = Status.Completed, OptionalNotes = "Lists, stacks, queues", DueDate = DateTime.Now.AddDays(50), InstructorId = 9, TermId = 2 },
            new Course { Name = "Computer Architecture", AnticipatedStart = DateTime.Now.AddDays(30), AnticipatedEnd = DateTime.Now.AddDays(60), CourseStatus = Status.Inactive, OptionalNotes = "CPU and memory", DueDate = DateTime.Now.AddDays(60), InstructorId = 10, TermId = 2 },
            new Course { Name = "Cloud Fundamentals", AnticipatedStart = DateTime.Now.AddDays(30), AnticipatedEnd = DateTime.Now.AddDays(60), CourseStatus = Status.Active, OptionalNotes = "Azure basics", DueDate = DateTime.Now.AddDays(57), InstructorId = 11, TermId = 2 },
            new Course { Name = "Networking Basics", AnticipatedStart = DateTime.Now.AddDays(30), AnticipatedEnd = DateTime.Now.AddDays(60), CourseStatus = Status.Completed, OptionalNotes = "OSI model", DueDate = DateTime.Now.AddDays(52), InstructorId = 12, TermId = 2 },

            // Term 3
            new Course { Name = "Algorithms", AnticipatedStart = DateTime.Now.AddDays(60), AnticipatedEnd = DateTime.Now.AddDays(90), CourseStatus = Status.Active, OptionalNotes = "Sorting and searching", DueDate = DateTime.Now.AddDays(85), InstructorId = 13, TermId = 3 },
            new Course { Name = "Cybersecurity Principles", AnticipatedStart = DateTime.Now.AddDays(60), AnticipatedEnd = DateTime.Now.AddDays(90), CourseStatus = Status.Active, OptionalNotes = "Security best practices", DueDate = DateTime.Now.AddDays(88), InstructorId = 14, TermId = 3 },
            new Course { Name = "DevOps Practices", AnticipatedStart = DateTime.Now.AddDays(60), AnticipatedEnd = DateTime.Now.AddDays(90), CourseStatus = Status.Completed, OptionalNotes = "CI/CD pipelines", DueDate = DateTime.Now.AddDays(80), InstructorId = 15, TermId = 3 },
            new Course { Name = "Artificial Intelligence Intro", AnticipatedStart = DateTime.Now.AddDays(60), AnticipatedEnd = DateTime.Now.AddDays(90), CourseStatus = Status.Inactive, OptionalNotes = "ML basics", DueDate = DateTime.Now.AddDays(90), InstructorId = 16, TermId = 3 },
            new Course { Name = "Capstone Project I", AnticipatedStart = DateTime.Now.AddDays(60), AnticipatedEnd = DateTime.Now.AddDays(90), CourseStatus = Status.Active, OptionalNotes = "Initial planning phase", DueDate = DateTime.Now.AddDays(89), InstructorId = 17, TermId = 3 },
            new Course { Name = "Technical Writing", AnticipatedStart = DateTime.Now.AddDays(60), AnticipatedEnd = DateTime.Now.AddDays(90), CourseStatus = Status.Completed, OptionalNotes = "Documentation skills", DueDate = DateTime.Now.AddDays(82), InstructorId = 18, TermId = 3 },
        };
            foreach (Course course in courses)
            {
                await _databaseService.AddAsync(course);
            }

            return courses;
        }

        internal async Task PopulateAssessments(List<Course> courses)
        {
            foreach (Course course in courses)
            {
                var assementPerformance = new Assessment { Name = $"{course.Name} PA", CourseId = course.Id, Start = course.AnticipatedStart, End = course.AnticipatedEnd, Type = AssessmentType.Performance, MinutesBeforeNotification = 30 };
                var assementObjective = new Assessment { Name = $"{course.Name} OA", CourseId = course.Id, Start = course.AnticipatedStart, End = course.AnticipatedEnd, Type = AssessmentType.Objective, MinutesBeforeNotification = 30 };

                await _databaseService.AddAsync(assementPerformance);
                await _databaseService.AddAsync(assementObjective);
            }
        }
    }
}
