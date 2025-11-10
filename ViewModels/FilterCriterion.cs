using CommunityToolkit.Mvvm.ComponentModel;

namespace StudentPerformanceApp.ViewModels
{
    // This class is now much simpler!
    public partial class FilterCriterion : ObservableObject
    {
        [ObservableProperty]
        private string selectedAttribute;

        [ObservableProperty]
        private string value;

        // The AvailableAttributes property has been removed.
    }
}