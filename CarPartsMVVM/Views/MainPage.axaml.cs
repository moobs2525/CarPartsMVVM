using System;
using Avalonia.Controls;
using Avalonia.Interactivity;
using CarPartsMVVM.ViewModels;

namespace CarPartsMVVM.Views;

public partial class MainPage : UserControl
{
    //main
    public MainPage()
    {
        InitializeComponent();
    }

    // Kaldes, når administratoren trykker på Log ud.
    private async void LogoutButton_OnClick(
        object? sender, RoutedEventArgs e)
    {
        // Forhindrer flere klik, mens logout udføres.
        LogoutButton.IsEnabled = false;

        try
        {
            await App.Api.LogoutAsync();

            var currentWindow = TopLevel.GetTopLevel(this) as Window;

            // New login window with a fresh LoginViewModel, so no old data is reused.
            var loginWindow = App.CreateLoginWindow();
            loginWindow.Show();

            currentWindow?.Close();
        }
        catch (Exception ex)
        {
            // Udskriver en fejl, hvis logout mislykkes.
            Console.WriteLine($"Fejl ved logout: {ex.Message}");

            // Informerer administratoren om fejlen.
            LogoutButton.Content = "Log ud mislykkedes";
        }
        finally
        {
            // Aktiverer knappen igen.
            LogoutButton.IsEnabled = true;
        }
    }
}