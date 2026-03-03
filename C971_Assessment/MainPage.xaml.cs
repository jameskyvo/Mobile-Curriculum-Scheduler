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
            await LoadTerms();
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
