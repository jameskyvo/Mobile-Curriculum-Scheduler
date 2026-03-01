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
