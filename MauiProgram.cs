using CommunityToolkit.Maui; // Make sure this is here if not already
using StudentPerformanceApp.ViewModels;
using StudentPerformanceApp.Services;

namespace StudentPerformanceApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            // Optional: Initialize Community Toolkit
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Register ViewModels and Services for Dependency Injection
        builder.Services.AddSingleton<MainViewModel>();
        builder.Services.AddSingleton<MainPage>(); // Register MainPage as a singleton

        // You can keep these as transient
        builder.Services.AddTransient<XmlTransformer>();

        return builder.Build();
    }
}