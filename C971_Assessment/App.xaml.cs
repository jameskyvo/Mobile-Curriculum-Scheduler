using C971_Assessment.Services;

namespace C971_Assessment
{
    public partial class App : Application
    {
        public App(DatabaseService database)
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}