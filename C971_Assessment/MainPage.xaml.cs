using C971_Assessment.Services;
using Microsoft.Maui.Controls.Platform;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace C971_Assessment
{
    public partial class MainPage : ContentPage
    {
        private readonly DatabaseService _database;
        private readonly DatabasePopulator _dbPopulator;
        public ObservableCollection<Term> Terms { get; set; } = new();
        public ObservableCollection<Course> Courses { get; set; } = new();

        private Term _selectedTerm;
        public Term SelectedTerm
        {
            get => _selectedTerm;
            set
            {
                _selectedTerm = value;
                OnPropertyChanged();
            }
        }
        private Course _selectedCourse;
        public Course SelectedCourse
        {
            get => _selectedCourse;
            set
            {
                _selectedCourse = value;
                OnPropertyChanged();
            }
        }
        public MainPage(DatabaseService database)
        {
            InitializeComponent();
            _database = database;
            _dbPopulator = new DatabasePopulator(_database);
            BindingContext = this;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await InitializeDatabase(_database);
            await LoadTerms();

            if (Terms.Any())
            {
                SelectedTerm = Terms[0];
            }
        }

        public async Task LoadTerms()
        {
            var termsFromDb = await _database.GetAllAsync<Term>();

            Terms.Clear();
            foreach (Term term in termsFromDb)
            {
                Terms.Add(term);
            }
        }

        private async void OnTermBtnClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var term = button.BindingContext as Term;

            await DisplayAlert("Term Clicked", "You clicked the button!", "Okay");
        }

        private async Task InitializeDatabase(DatabaseService database)
        {
            // Ensure DB is initialized and tables created
            await database.Init();

            // Checking each table to ensure its empty before initialization
            var instructors = await database.GetAllAsync<Instructor>();
            var terms = await database.GetAllAsync<Term>();
            var courses = await database.GetAllAsync<Course>();
            var assessments = await database.GetAllAsync<Assessment>();


            if (instructors.Count != 0 || terms.Count != 0)
            {
                return;
            }

            if (courses.Count != 0 || assessments.Count != 0)
            {
                return;
            }

            var populator = new DatabasePopulator(database);

            // Populate with 18 instructors
            await populator.PopulateInstructors();

            // Have three terms
            await populator.PopulateTerms();

            // Have a class for each instructor
            courses = await populator.PopulateCourses();

            // Have two assessments for each course, one a PA and one an OA
            await populator.PopulateAssessments(courses);
        }

        private async void OnStartDateChanged(object sender, DateChangedEventArgs e)
        {
            if (SelectedTerm == null)
                return;

            var oldDate = e.OldDate;
            var newDate = e.NewDate;
            if (newDate > SelectedTerm.End)
            {
                SelectedTerm.End = newDate.AddDays(30);
            }

            // Update date in db
            SelectedTerm.Start = newDate;
            await _database.UpdateAsync(SelectedTerm);
        }

        private async void OnEndDateChanged(object sender, DateChangedEventArgs e)
        {
            if (SelectedTerm == null)
                return;

            var oldDate = e.OldDate;
            var newDate = e.NewDate;


            if (newDate < SelectedTerm.Start)
            {
                newDate = oldDate;
                await DisplayAlert("Invalid Date", "End Date cannot be before Start Date", "Okay");
            }
            // Update date in db
            SelectedTerm.End = newDate;
            await _database.UpdateAsync(SelectedTerm);
        }

        private async void OnTermNameChanged(object sender, EventArgs e)
        {
            var entry = (Entry)sender;
            SelectedTerm.Name = entry.Text;
            await _database.UpdateAsync(SelectedTerm);
        }

        private async void LoadCourses(object sender, SelectionChangedEventArgs e)
        {
            var coursesFromDb = await _database.GetAllAsync<Course>();
            Courses.Clear();

            // get all courses where selected term id is equal to the courses termid


            foreach (Course course in coursesFromDb)
            {
                if (course.TermId == _selectedTerm.Id)
                {
                    Courses.Add(course);
                }
            }
        }

        private async void OpenAddCoursesPage(object sender, EventArgs e)
        {
            var page = new AddCourse(_selectedTerm, _database);
            await Navigation.PushAsync(page);
        }

        private void OnCourseSelected(object sender, SelectionChangedEventArgs e)
        {
            if (_selectedCourse == null)
            {
                return;
            }

            EditCourse editCourse = new EditCourse(_selectedTerm, _database, _selectedCourse);
            Navigation.PushAsync(editCourse);
        }
    }
}
