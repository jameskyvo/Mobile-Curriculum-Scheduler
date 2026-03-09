using SQLite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace C971_Assessment
{
    public class Course : INotifyPropertyChanged
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime AnticipatedStart { get; set; }
        public DateTime AnticipatedEnd { get; set; }
        public Status CourseStatus { get; set; }
        public string OptionalNotes { get; set; } = string.Empty;
        public DateTime DueDate { get; set; }
        [NotNull]
        public int InstructorId { get; set; }
        [NotNull]
        public int TermId { get; set; }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    public enum Status
    {
        Active,
        Completed,
        Inactive,
    }

}
