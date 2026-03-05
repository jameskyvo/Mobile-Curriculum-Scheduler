using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C971_Assessment
{
    internal class Course
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime AnticipatedStart { get; set; }
        public DateTime AnticipatedEnd { get; set; }
        public Status CourseStatus { get; set; }
        public string? OptionalNotes { get; set; }
        public DateTime DueDate { get; set; }
        [NotNull]
        public int InstructorId { get; set; }
        [NotNull]
        public int TermId { get; set; }
    }
    public enum Status
    {
        Active,
        Completed,
        Inactive,
    }

}
