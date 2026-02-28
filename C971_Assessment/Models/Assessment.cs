using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C971_Assessment
{
    public class Assessment
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        [NotNull]
        public int CourseId { get; set; }
        [NotNull]
        public string Name { get; set; }
        [NotNull]
        public AssessmentType Type { get; set; }
        public string? Start { get; set; }
        public string? End { get; set; }
        public int MinutesBeforeNotification { get; set; }
    }

    public enum AssessmentType {
        Objective,
        Performance,
    }
}
