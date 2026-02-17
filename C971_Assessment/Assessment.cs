using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C971_Assessment
{
    internal class Assessment
    {
        public required string Name { get; set; }
        public AssessmentType Type { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public int MinutesBeforeNotification { get; set; }
    }

    enum AssessmentType {
        Objective,
        Performance,
    }
}
