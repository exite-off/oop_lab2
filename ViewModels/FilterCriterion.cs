using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;

namespace StudentPerformanceApp.ViewModels
{
    public partial class FilterCriterion : ObservableObject
    {
        [ObservableProperty]
        private string selectedAttribute;

        [ObservableProperty]
        private string value;

        public ObservableCollection<string> AvailableAttributes { get; set; }
    }
}