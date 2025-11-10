using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StudentPerformanceApp.Models;
using StudentPerformanceApp.Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace StudentPerformanceApp.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private string _xmlContent;
        private Dictionary<string, IXmlAnalysisStrategy> _strategies;

        [ObservableProperty]
        private string xmlFilePath;

        [ObservableProperty]
        private string xsltFilePath;

        [ObservableProperty]
        private string selectedAnalysisStrategy;

        [ObservableProperty]
        private ObservableCollection<Student> students;

        public ObservableCollection<string> AnalysisStrategies { get; }
        public ObservableCollection<FilterCriterion> FilterCriteria { get; }
        public ObservableCollection<string> AvailableAttributes { get; }

        public MainViewModel()
        {
            Students = new ObservableCollection<Student>();
            FilterCriteria = new ObservableCollection<FilterCriterion>();
            AvailableAttributes = new ObservableCollection<string>();

            _strategies = new Dictionary<string, IXmlAnalysisStrategy>
            {
                { "LINQ to XML", new LinqToXmlAnalysisStrategy() },
                { "DOM API", new DomAnalysisStrategy() },
                { "SAX API", new SaxAnalysisStrategy() }
            };
            AnalysisStrategies = new ObservableCollection<string>(_strategies.Keys);
            SelectedAnalysisStrategy = AnalysisStrategies.FirstOrDefault();
        }

        [RelayCommand]
        private async Task SelectXmlFile()
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Select an XML file",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>> { { DevicePlatform.WinUI, new[] { ".xml" } } })
            });

            if (result != null)
            {
                XmlFilePath = result.FullPath;
                _xmlContent = await File.ReadAllTextAsync(XmlFilePath);
                ExtractAttributesFromXml();
                ApplyFilter();
            }
        }

        [RelayCommand]
        private async Task SelectXsltFile()
        {
            var result = await FilePicker.PickAsync(new PickOptions
            {
                PickerTitle = "Select an XSLT file",
                FileTypes = new FilePickerFileType(new Dictionary<DevicePlatform, IEnumerable<string>> { { DevicePlatform.WinUI, new[] { ".xsl", ".xslt" } } })
            });

            if (result != null)
            {
                XsltFilePath = result.FullPath;
            }
        }

        [RelayCommand]
        private void AddFilter()
        {
            // We no longer need to pass the attributes collection here.
            FilterCriteria.Add(new FilterCriterion());
        }

        [RelayCommand]
        private void RemoveFilter(FilterCriterion criterion)
        {
            if (criterion != null)
            {
                FilterCriteria.Remove(criterion);
            }
        }

        [RelayCommand]
        private void ApplyFilter()
        {
            if (string.IsNullOrEmpty(_xmlContent) || string.IsNullOrEmpty(SelectedAnalysisStrategy)) return;

            var strategy = _strategies[SelectedAnalysisStrategy];
            var searchCriteria = new Dictionary<string, string>();
            foreach (var criterion in FilterCriteria.Where(c => !string.IsNullOrEmpty(c.SelectedAttribute)))
            {
                searchCriteria[criterion.SelectedAttribute] = criterion.Value ?? "";
            }

            var result = strategy.Analyze(_xmlContent, searchCriteria);
            Students.Clear();
            foreach (var student in result)
            {
                Students.Add(student);
            }
        }

        [RelayCommand]
        private void ClearAll()
        {
            // 1. Clear the results
            Students.Clear();

            // 2. Clear the filter UI
            FilterCriteria.Clear();

            // 3. Reset the file paths and loaded content
            XmlFilePath = string.Empty;
            XsltFilePath = string.Empty;
            _xmlContent = null; // This is important!

            // 4. Clear the attributes that were loaded from the old file
            AvailableAttributes.Clear();
        }

        [RelayCommand]
        private async Task TransformAndOpen()
        {
            if (string.IsNullOrEmpty(XmlFilePath) || string.IsNullOrEmpty(XsltFilePath))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Please select both XML and XSLT files.", "OK");
                return;
            }
            try
            {
                var transformer = new XmlTransformer();
                string htmlPath = transformer.Transform(XmlFilePath, XsltFilePath);
                await Launcher.OpenAsync(new OpenFileRequest
                {
                    File = new ReadOnlyFile(htmlPath)
                });
            }
            catch (System.Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Transform Error", $"An error occurred: {ex.Message}", "OK");
            }
        }

        [RelayCommand]
        private async Task RequestExit()
        {
            bool answer = await Application.Current.MainPage.DisplayAlert("Exit Confirmation", "Are you sure you want to quit the application?", "Yes", "No");
            if (answer)
            {
                Application.Current.Quit();
            }
        }

        private void ExtractAttributesFromXml()
        {
            if (string.IsNullOrEmpty(_xmlContent)) return;

            var xDoc = XDocument.Parse(_xmlContent);
            var attributes = xDoc.Descendants("Student")
                .SelectMany(e => e.Attributes())
                .Select(a => a.Name.LocalName)
                .Distinct()
                .OrderBy(name => name);

            AvailableAttributes.Clear();
            foreach (var attr in attributes)
            {
                AvailableAttributes.Add(attr);
            }
        }
    }
}