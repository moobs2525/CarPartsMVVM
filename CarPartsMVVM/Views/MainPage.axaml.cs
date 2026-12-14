using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using CarPartsMVVM.ViewModels;

namespace CarPartsMVVM.Views;

// Handles initialization and logout functionality for the main page.
public partial class MainPage : UserControl
{
    // Initializes the view and its XAML components.
    public MainPage()
    {
        InitializeComponent();
    }

    // Handles the administrator's logout process.
    private async void LogoutButton_OnClick(
        object? sender, RoutedEventArgs e)
    {
        // Prevents multiple clicks during the logout process.
        LogoutButton.IsEnabled = false;

        try
        {
            // Sends a logout request to the API.
            await App.Api.LogoutAsync();

            var currentWindow = TopLevel.GetTopLevel(this) as Window;

            // Creates a new login window with a fresh LoginViewModel.
            var loginWindow = App.CreateLoginWindow();
            loginWindow.Show();

            // Closes the current administration window.
            currentWindow?.Close();
        }
        catch (Exception ex)
        {
            // Logs the error and informs the administrator if logout fails.
            Console.WriteLine($"Fejl ved logout: {ex.Message}");

            LogoutButton.Content = "Log ud mislykkedes";
        }
        finally
        {
            // Re-enables the logout button.
            LogoutButton.IsEnabled = true;
        }
    }
}