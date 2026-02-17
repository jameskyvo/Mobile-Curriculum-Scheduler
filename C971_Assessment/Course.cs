using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C971_Assessment
{
    internal class Course
    {
        public required string Name { get; set; }
        public DateTime AnticipatedStart { get; set; }
        public DateTime AnticipatedEnd { get; set; }
        public Status CourseStatus { get; set; }
        public string? OptionalNotes { get; set; }
        public DateTime DueDate { get; set; }
        public required Instructor Instructor { get; set; }
    }
    enum Status
    {
        Active,
        Completed,
        Inactive,
    }

}
