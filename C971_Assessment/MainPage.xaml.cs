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

            Instructor instructor = new Instructor();

            instructor.Email = "Email@gmail.com";
            instructor.Name = "John Doe";
            instructor.Phone = "555-555-5555";

            await _database.AddAsync(instructor);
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
