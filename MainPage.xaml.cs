using StudentPerformanceApp.ViewModels;

namespace StudentPerformanceApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    // This handler triggers the ApplyFilter command when the user presses Enter in a filter text box
    private void Filter_Completed(object sender, EventArgs e)
    {
        if (BindingContext is MainViewModel vm)
        {
            vm.ApplyFilterCommand.Execute(null);
        }
    }
}