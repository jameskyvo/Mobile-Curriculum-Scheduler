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
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public int MinutesBeforeNotification { get; set; }
    }

    public enum AssessmentType {
        Objective,
        Performance,
    }
}
