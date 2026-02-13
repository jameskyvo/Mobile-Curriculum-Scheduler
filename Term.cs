using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C971_Assessment
{
    internal class Term
    {
        public string? Name { get; set; }
        public List<Course> Courses { get; set; } = [];
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
    }
}
