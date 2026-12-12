using CarPartsMVVM.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Net;
using System.Net.Http;
using System.Net.NetworkInformation;
using System.Threading.Tasks;

namespace CarPartsMVVM.ViewModels;

public partial class LoginViewModel : ObservableObject
{
    private readonly IApiClient _api;

    public LoginViewModel(IApiClient api)
    {
        _api = api;
    }

    // Bound to the two TextBoxes and the status text in the View.
    [ObservableProperty] private string _username = "";
    [ObservableProperty] private string _password = "";
    [ObservableProperty] private string _status = "";

    // Raised when an admin has logged in successfully.
    // Whoever owns navigation (App now, ShellViewModel in Step 3) listens to this.
    public event Action? LoginSucceeded;

    // An async RelayCommand is automatically disabled while it runs,
    // so we no longer need LoginButton.IsEnabled = false/true.
    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Username) ||
            string.IsNullOrWhiteSpace(Password))
        {
            Status = "Indtast brugernavn og adgangskode.";
            return;
        }

        try
        {
            Status = "Logger ind...";

            // Sends credentials; the HttpClient receives the auth cookie.
            await _api.SendUsernameAsync(Username, Password);

            // Checks admin rights through the API's admin policy.
            bool isAdmin = await _api.CheckAdminAsync();

            if (!isAdmin)
            {
                await _api.LogoutAsync();
                Status = "Kun administratorer har adgang, eller login kunne ikke bekræftes.";
                return;
            }

            // Clear the password and tell the outside world we're done.
            Password = "";
            Status = "";
            LoginSucceeded?.Invoke();
        }
        catch (HttpRequestException ex)
        {
            Status = ex.StatusCode == HttpStatusCode.Unauthorized
                ? "Forkert brugernavn eller adgangskode."
                : $"Fejl ved kommunikation med API: {ex.Message}";
        }
        catch (Exception ex)
        {
            Status = $"Fejl: {ex.Message}";
        }
    }
}
