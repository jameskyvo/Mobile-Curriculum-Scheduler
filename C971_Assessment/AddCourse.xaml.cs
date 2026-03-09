using C971_Assessment.Services;
using System.Threading.Tasks;

namespace C971_Assessment;

public partial class AddCourse : ContentPage
{
    private Term _selectedTerm;
    private DatabaseService _database;
    private List<Instructor> _instructors = new();
    public Instructor? _selectedInstructor { get; set; }
    public AddCourse(Term selectedTerm, DatabaseService dbService)
	{
		InitializeComponent();
        _selectedTerm = selectedTerm;
        _database = dbService;
        CourseStatusPicker.ItemsSource = Enum.GetValues(typeof(Status));
        
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        CourseStatusPicker.SelectedItem = Status.Active;
        _instructors = await _database.GetAllAsync<Instructor>();
        InstructorPicker.ItemsSource = _instructors;
        _selectedInstructor = _instructors[0];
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

    private async void AddButtonClicked(object sender, EventArgs e)
    {
        try
        {
            Course course = new Course
            {
                Name = CourseName.Text,
                AnticipatedStart = StartDate.Date,
                AnticipatedEnd = EndDate.Date,
                CourseStatus = (Status)CourseStatusPicker.SelectedItem,
                OptionalNotes = OptionalNotes.Text,
                DueDate = DueDate.Date,
                InstructorId = _selectedInstructor.Id,
                TermId = _selectedTerm.Id,
            };

            await _database.AddAsync(course);
            await Navigation.PopToRootAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "Okay");
        }
    }

    private void OnInstructorChanged(object sender, EventArgs e)
    {
        _selectedInstructor = (Instructor)InstructorPicker.SelectedItem;
    }

    private async void CancelButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync();
    }
}