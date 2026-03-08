using C971_Assessment.Services;

namespace C971_Assessment;

public partial class AddCourse : ContentPage
{
    private Term _selectedTerm;
    private DatabaseService _database;
    private List<Instructor> _instructors = new();
	public AddCourse(Term selectedTerm, DatabaseService dbService)
	{
		InitializeComponent();
        _selectedTerm = selectedTerm;
        _database = dbService;
        CourseStatusPicker.ItemsSource = Enum.GetValues(typeof(Status));
        InstructorPicker.ItemsSource = _instructors;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        CourseStatusPicker.SelectedItem = Status.Active;
        _instructors = await _database.GetAllAsync<Instructor>();
        InstructorPicker.ItemsSource = _instructors;
        InstructorPicker.SelectedItem = _instructors[0];
    }

    private void OnDueDateChanged(object sender, DateChangedEventArgs e)
    {

    }

    private void OnStartDateChanged(object sender, DateChangedEventArgs e)
    {

    }

    private void OnEndDateChanged(object sender, DateChangedEventArgs e)
    {

    }
}