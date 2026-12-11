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
            // Sender en logout-request til API'et.
            // API'et fjerner vores authentication-cookie.
            await App.Api.LogoutAsync();

            // Finder det vindue, som MainPage befinder sig i.
            var currentWindow = TopLevel.GetTopLevel(this) as Window;

            // Opretter et nyt loginvindue med en ny ViewModel.
            // Dette sikrer, at tidligere data ikke genbruges.
            var loginWindow = new Login
            {
                DataContext = new MainPageModel()
            };

            // Viser det nye loginvindue.
            loginWindow.Show();

            // Lukker det tidligere vindue.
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