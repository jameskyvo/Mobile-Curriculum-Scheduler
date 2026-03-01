using C971_Assessment.Services;

namespace C971_Assessment
{
    public partial class MainPage : ContentPage
    {
        private readonly DatabaseService _database;
        private readonly DatabasePopulator _dbPopulator;
        public MainPage(DatabaseService database)
        {
            InitializeComponent();
            _database = database;
            _dbPopulator = new DatabasePopulator(_database);
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Ensure DB is initialized and table created
            await _database.Init();

            // Populate with 18 instructors
            await _dbPopulator.PopulateInstructors();

            // Have three terms
            await _dbPopulator.PopulateTerms();

            // Have a class for each instructor
            List<Course> courses = await _dbPopulator.PopulateCourses();

            // Have two assessments for each course, one a PA and one an OA
            await _dbPopulator.PopulateAssessments(courses);
        }

        //private void OnCounterClicked(object? sender, EventArgs e)
        //{
        //    count++;

        //    if (count == 1)
        //        CounterBtn.Text = $"Clicked {count} time";
        //    else
        //        CounterBtn.Text = $"Clicked {count} times";

        //    SemanticScreenReader.Announce(CounterBtn.Text);
        //}
    }
}
