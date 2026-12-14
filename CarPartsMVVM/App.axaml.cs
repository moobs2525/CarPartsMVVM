using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CarPartsMVVM.Models;
using CarPartsMVVM.ViewModels;
using CarPartsMVVM.Views;

namespace CarPartsMVVM;

// Manages application initialization and navigation after login.
public partial class App : Application
{
    // Defines the API connection using HTTPS for secure authentication cookies.
    //public static ApiClient Api { get; } = new("http://localhost:5444");
    public static ApiClient Api { get; } = new("https://localhost:7525");

    // Loads the application's XAML resources.
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    // Sets the login window as the initial application window.
    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = CreateLoginWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }

    // Creates the login window and connects it to its ViewModel.
    public static Window CreateLoginWindow()
    {
        var loginVm = new LoginViewModel(Api);
        var window = new Login { DataContext = loginVm };

        // Handles the successful login event.
        loginVm.LoginSucceeded += async () =>
        {
            // Replaces the login content with MainPage and its ViewModel.
            var mainVm = new MainPageModel(Api);
            window.Content = new MainPage { DataContext = mainVm };

            // Loads product and employee data from the API.
            await mainVm.LoadPostsAsync();
            await mainVm.LoadEmployeesAsync();
        };

        return window;
    }
}