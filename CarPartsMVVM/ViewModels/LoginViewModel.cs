using CarPartsMVVM.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Threading.Tasks;

namespace CarPartsMVVM.ViewModels;

// Handles login, authentication and administrator authorization.
public partial class LoginViewModel : ObservableObject
{
    private readonly IApiClient _api;

    // Receives the API client through dependency injection.
    public LoginViewModel(IApiClient api)
    {
        _api = api;
    }

    // Observable properties used for data binding in the login view.
    [ObservableProperty] private string _username = "";
    [ObservableProperty] private string _password = "";
    [ObservableProperty] private string _status = "";

    // Notifies the application when an administrator successfully logs in.
    public event Action? LoginSucceeded;

    // Handles the login process and prevents concurrent command execution.
    [RelayCommand]
    private async Task LoginAsync()
    {
        // Validates the required login fields.
        if (string.IsNullOrWhiteSpace(Username) ||
            string.IsNullOrWhiteSpace(Password))
        {
            Status = "Indtast brugernavn og adgangskode.";
            return;
        }

        try
        {
            Status = "Logger ind...";

            // Sends credentials to the API and receives the authentication cookie.
            await _api.SendUsernameAsync(Username, Password);

            // Checks administrator authorization through the API.
            bool isAdmin = await _api.CheckAdminAsync();

            // Denies access and logs out users without administrator rights.
            if (!isAdmin)
            {
                await _api.LogoutAsync();
                Status = "Kun administratorer har adgang, eller login kunne ikke bekræftes.";
                return;
            }

            // Clears login data and raises the successful login event.
            Password = "";
            Status = "";
            LoginSucceeded?.Invoke();
        }
        catch (HttpRequestException ex)
        {
            // Handles invalid credentials and API communication errors.
            Status = ex.StatusCode == HttpStatusCode.Unauthorized
                ? "Forkert brugernavn eller adgangskode."
                : $"Fejl ved kommunikation med API: {ex.Message}";
        }
        catch (Exception ex)
        {
            // Handles unexpected errors.
            Status = $"Fejl: {ex.Message}";
        }
    }
}