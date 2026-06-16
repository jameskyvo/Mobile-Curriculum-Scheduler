using C971_Assessment.Services;

namespace C971_Assessment;

public partial class EditCourse : ContentPage
{
    private Term _selectedTerm;
    private DatabaseService _database;
    private List<Instructor> _instructors = new();
    public Instructor? _selectedInstructor { get; set; }
    public Course _selectedCourse { get; set; }
    public EditCourse(Term selectedTerm, DatabaseService dbService, Course selectedCourse)
    {
        InitializeComponent();
        _selectedTerm = selectedTerm;
        _selectedCourse = selectedCourse;
        _database = dbService;
        CourseStatusPicker.ItemsSource = Enum.GetValues(typeof(Status));
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        _instructors = await _database.GetAllAsync<Instructor>();
        InstructorPicker.ItemsSource = _instructors;
        _selectedInstructor = _instructors.First(i => i.Id == _selectedCourse.InstructorId);

        try
        {
            CourseName.Text = _selectedCourse.Name;
            StartDate.Date = _selectedCourse.AnticipatedStart;
            EndDate.Date = _selectedCourse.AnticipatedEnd;
            CourseStatusPicker.SelectedItem = _selectedCourse.CourseStatus;
            OptionalNotes.Text = _selectedCourse.OptionalNotes;
            DueDate.Date = _selectedCourse.DueDate;
            InstructorPicker.SelectedItem = _selectedInstructor;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "Okay");
        }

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

    private void OnCancelClicked(object sender, EventArgs e)
    {
        Navigation.PopToRootAsync();
    }
}