using C971_Assessment.Services;

namespace C971_Assessment
{
    public partial class App : Application
    {
        public App(DatabaseService database)
        {
            InitializeComponent();
            InitializeDatabase(database);

        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }

        private async void InitializeDatabase(DatabaseService database)
        {
            // Ensure DB is initialized and table created
            await database.Init();
            var populator = new DatabasePopulator(database);

            // Populate with 18 instructors
            await populator.PopulateInstructors();

            // Have three terms
            await populator.PopulateTerms();

            // Have a class for each instructor
            List<Course> courses = await populator.PopulateCourses();

            // Have two assessments for each course, one a PA and one an OA
            await populator.PopulateAssessments(courses);
        }
    }
}