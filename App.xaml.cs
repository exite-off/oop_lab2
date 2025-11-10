namespace StudentPerformanceApp
{
    public partial class App : Application
    {
        public App(MainPage mainPage) // Use dependency injection to get the MainPage
        {
            InitializeComponent();

            MainPage = mainPage; // Set the main page of the application
        }
    }
}