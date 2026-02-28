using C971_Assessment.Services;

namespace C971_Assessment
{
    public partial class MainPage : ContentPage
    {
        private readonly DatabaseService _database;
        public MainPage(DatabaseService database)
        {
            InitializeComponent();
            _database = database;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Ensure DB is initialized and table created
            await _database.Init();

            // Populate with 18 instructors
            List<Instructor> instructors = await _database.PopulateInstructors();

            // Have three terms
            _database.PopulateTerms();

            // Have a class for each instructor
            _database.PopulateCourses(instructors);
            // Assign 6 classes to each terms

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
