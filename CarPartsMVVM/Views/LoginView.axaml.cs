using System.Net;
using System.Net.Http;
using Avalonia.Controls;
using Avalonia.Interactivity;
using CarPartsMVVM.ViewModels;

namespace CarPartsMVVM.Views;

public partial class Login : Window
{
    public Login()
    {
        InitializeComponent();
    }

    //
    public void ShowPage (Control page)
    // Udskifter indholdet i vores vindue.
    public void ShowPage(Control page)
    {
        Content = page;
    }

    // Kaldes, når medarbejderen trykker på Login-knappen.
    private async void LoginButton_OnClick(
        object? sender, RoutedEventArgs e)
    {
        // Kontrollerer, at begge felter er udfyldt.
        if (string.IsNullOrWhiteSpace(Username.Text) ||
            string.IsNullOrWhiteSpace(Password.Text))
        {
            StatusText.Text =
                "Indtast brugernavn og adgangskode.";

            return;
        }

        // Forhindrer flere loginforsøg på samme tid.
        LoginButton.IsEnabled = false;

        try
        {
            StatusText.Text = "Logger ind...";

            // Sender loginoplysninger til API'et.
            await App.Api.SendUsernameAsync(
                Username.Text, Password.Text);

            // Kontrollerer administratorrettigheder
            // gennem API'ets admin-policy.
            bool isAdmin = await App.Api.CheckAdminAsync();

            // Hvis medarbejderen ikke har administratoradgang,
            // afsluttes login-sessionen.
            if (!isAdmin)
            {
                await App.Api.LogoutAsync();

                StatusText.Text =
                    "Kun administratorer har adgang, eller login kunne ikke bekræftes.";

                return;
            }

            // Kontrollerer, at vores ViewModel er tilgængelig.
            if (DataContext is MainPageModel viewModel)
            {
                // Opretter hovedsiden med vores eksisterende ViewModel.
                var mainPage = new MainPage
                {
                    DataContext = viewModel
                };

                // Fjerner adgangskoden fra loginfeltet.
                Password.Text = "";

                // Viser hovedsiden.
                ShowPage(mainPage);

                // Henter alle produkter fra API'et.
                await viewModel.LoadPostsAsync();

                // Henter alle medarbejdere fra API'et.
                await viewModel.LoadEmployeesAsync();
            }
            else
            {
                await App.Api.LogoutAsync();

                StatusText.Text =
                    "ViewModel blev ikke fundet.";
            }
        }
        catch (HttpRequestException ex)
        {
            // Kontrollerer, om API'et har afvist loginoplysningerne.
            if (ex.StatusCode == HttpStatusCode.Unauthorized)
            {
                StatusText.Text =
                    "Forkert brugernavn eller adgangskode.";
            }
            else
            {
                StatusText.Text =
                    $"Fejl ved kommunikation med API: {ex.Message}";
            }
        }
        catch (System.Exception ex)
        {
            StatusText.Text = $"Fejl: {ex.Message}";
        }
        finally
        {
            // Aktiverer login-knappen igen.
            LoginButton.IsEnabled = true;
        }
    }
}