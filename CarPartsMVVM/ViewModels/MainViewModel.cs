using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CarPartsMVVM.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CarPartsMVVM.ViewModels;

public partial class MainPageModel : ObservableObject
{
    private readonly ApiClient _api = App.Api;                                                                                                                                                   
                                                                                                                                                                                                          
      [ObservableProperty]                                                                                                                                                                                
      private string _status = "";   
      
      //------------------------------------------------------------------
    
        // Liste over opslag, som vises i vores DataGrid.
        // ObservableCollection giver automatisk besked til View,
        // når elementer tilføjes eller fjernes.
      public ObservableCollection<PostDto> Posts { get; } = new();



// Henter alle opslag fra API'et.

      [RelayCommand]
      public async Task LoadPostsAsync()
      {
          try
          {
              Status = "Henter produkter...";

              // Henter alle opslag gennem vores ApiClient.
              var posts = await _api.GetPostsAsync();

              // Tømmer den eksisterende liste, så vi undgår
              // dubletter, når produkterne indlæses igen.
              Posts.Clear();

              // Tilføjer hvert opslag til vores ObservableCollection.
              foreach (var post in posts)
              {
                  Posts.Add(post);
              }

              // Viser antallet af hentede opslag.
              Status = $"{Posts.Count} produkter hentet.";
          }
          catch (Exception ex)
          {
              // Viser en fejlbesked, hvis data ikke kunne hentes.
              Status = $"Fejl ved hentning af produkter: {ex.Message}";
          }
      }
      
      //----------------------------------------------------------------------
                                                                                                                                                                                                          
      [RelayCommand]                                                                                                                                                                                      
      private async Task SendTestAsync()                                                                                                                                                                  
      {                                                                                                                                                                                                   
          try   { Status = await _api.CreateTestPostAsync(); }                                                                                                                                            
          catch (HttpRequestException ex) { Status = $"Fejl: {ex.Message}"; }                                                                                                                             
      }
    
      //-- til employee delen------
      // Indeholder de medarbejdere, som vises i EmployeesView.
        // ObservableCollection informerer automatisk View,
        // når medarbejdere tilføjes eller fjernes fra listen.
      public ObservableCollection<EmployeeReadDto> Employees { get; }
          = new();
      
      // Statusbesked til EmployeesView.
      [ObservableProperty]
      private string _employeeStatus = "";
      
      // Henter medarbejdere fra API'et og opdaterer vores collection.
      [RelayCommand]
      public async Task LoadEmployeesAsync()
      {
          try
          {
              EmployeeStatus = "Henter medarbejdere...";

              // Henter medarbejdere gennem ApiClient.
              var employees = await _api.GetEmployeesAsync();

              // Fjerner tidligere data, så vi undgår dubletter.
              Employees.Clear();

              // Tilføjer hver medarbejder til vores ObservableCollection.
              foreach (var employee in employees)
              {
                  Employees.Add(employee);
              }

              // Viser antallet af hentede medarbejdere.
              EmployeeStatus = $"{Employees.Count} medarbejdere hentet.";
          }
          catch (Exception ex)
          {
              EmployeeStatus = $"Fejl ved hentning af medarbejdere: {ex.Message}";
          }
      }
      //------------------------NY KODE START------------------------

// Indeholder den medarbejder, som er valgt i DataGrid.
[ObservableProperty]
private EmployeeReadDto? _selectedEmployee;


//------------------------------------------------------------
// Properties til oprettelse og opdatering af medarbejdere.
// ObservableProperty genererer automatisk public properties,
// som vi kan anvende til binding i vores axml.

[ObservableProperty]
private string _employeeName = "";

[ObservableProperty]
private string _employeeUsername = "";

[ObservableProperty]
private string _employeePassword = "";


[ObservableProperty]
private EmployeeRoles _employeeRole = EmployeeRoles.standard;

public EmployeeRoles[] EmployeeRoleOptions { get; }
    = Enum.GetValues<EmployeeRoles>();

[ObservableProperty]
private string _employeeStreet = "";

[ObservableProperty]
private string _employeeCity = "";

[ObservableProperty]
private string _employeePostalCode = "";


//------------------------------------------------------------

// Opretter en ny medarbejder gennem vores ApiClient.
[RelayCommand]
public async Task CreateEmployeeAsync()
{
    try
    {
        // Kontrollerer, at de nødvendige felter er udfyldt.
        if (string.IsNullOrWhiteSpace(EmployeeName) ||
            string.IsNullOrWhiteSpace(EmployeeUsername) ||
            string.IsNullOrWhiteSpace(EmployeePassword))
        {
            EmployeeStatus = "Navn, brugernavn og adgangskode skal udfyldes.";
            return;
        }

        EmployeeStatus = "Opretter medarbejder...";

        // Sender medarbejderens oplysninger til ApiClient.
        await _api.CreateEmployeeAsync(
            EmployeeName,
            (int)EmployeeRole,
            EmployeeUsername,
            EmployeePassword,
            EmployeeStreet,
            EmployeeCity,
            EmployeePostalCode);

        // Nulstiller indtastningsfelterne.
        ClearEmployeeFields();

        // Henter medarbejderne igen, så DataGrid opdateres.
        await LoadEmployeesAsync();
    }
    catch (Exception ex)
    {
        EmployeeStatus = $"Fejl ved oprettelse: {ex.Message}";
    }
}


//------------------------------------------------------------

// Opdaterer den valgte medarbejders navn
// og eventuelt adgangskode.
[RelayCommand]
public async Task UpdateEmployeeAsync()
{
    try
    {
        // Kontrollerer, at der er valgt en medarbejder,
        // og at medarbejderen har et gyldigt ID.
        if (SelectedEmployee == null ||
            string.IsNullOrWhiteSpace(SelectedEmployee._Id))
        {
            EmployeeStatus = "Vælg en medarbejder med et gyldigt ID.";
            return;
        }

        // Kontrollerer, at medarbejderens navn er udfyldt.
        if (string.IsNullOrWhiteSpace(EmployeeName))
        {
            EmployeeStatus = "Medarbejderens navn skal udfyldes.";
            return;
        }

        EmployeeStatus = "Opdaterer medarbejder...";

        // Sender medarbejderens ID, navn og eventuelle
        // nye adgangskode til ApiClient.
        await _api.UpdateEmployeeAsync(
            SelectedEmployee._Id,
            EmployeeName,
            EmployeePassword);

        // Nulstiller indtastningsfelterne.
        ClearEmployeeFields();

        // Opdaterer medarbejderlisten i DataGrid.
        await LoadEmployeesAsync();
    }
    catch (Exception ex)
    {
        EmployeeStatus = $"Fejl ved opdatering: {ex.Message}";
    }
}


//------------------------------------------------------------

// Sletter den valgte medarbejder.
// Denne metode skal først forbindes til brugerfladen,
// når vi har lavet et bekræftelsesvindue.
[RelayCommand]
public async Task DeleteEmployeeAsync()
{
    try
    {
        // Kontrollerer, at der er valgt en medarbejder,
        // og at medarbejderen har et gyldigt ID.
        if (SelectedEmployee == null ||
            string.IsNullOrWhiteSpace(SelectedEmployee._Id))
        {
            EmployeeStatus = "Vælg en medarbejder med et gyldigt ID.";
            return;
        }

        EmployeeStatus = "Sletter medarbejder...";

        // Sender medarbejderens ID til ApiClient.
        await _api.DeleteEmployeeAsync(SelectedEmployee._Id);

        // Fjerner den valgte medarbejder.
        SelectedEmployee = null;

        // Nulstiller indtastningsfelterne.
        ClearEmployeeFields();

        // Henter medarbejderne igen, så DataGrid opdateres.
        await LoadEmployeesAsync();
    }
    catch (Exception ex)
    {
        EmployeeStatus = $"Fejl ved sletning: {ex.Message}";
    }
}


//------------------------------------------------------------

// Nulstiller vores indtastningsfelter.
public void ClearEmployeeFields()
{
    EmployeeName = "";
    EmployeeUsername = "";
    EmployeePassword = "";
    EmployeeStreet = "";
    EmployeeCity = "";
    EmployeePostalCode = "";

    // Nulstiller rollen til almindelig medarbejder.
    EmployeeRole = EmployeeRoles.standard;
}


//------------------------NY KODE SLUT------------------------
    
    /*
    private readonly ApiClient _apiClient = new("https://localhost:5444");

    [ObservableProperty] private string _username = "Chef";
    [ObservableProperty] private string _password = "";
    [ObservableProperty] private bool _loggedIn;
    [ObservableProperty] private string _message = ""; 

    [ObservableProperty] private MedarbejderDto? _chosen;
    [ObservableProperty] private bool _active;
    [ObservableProperty] private bool _accessProducts;
    [ObservableProperty] private bool _accessStatistics;
    
    [ObservableProperty] private string _newUserName = "";
    [ObservableProperty] private string _newPassword = "";
    [ObservableProperty] private string _newRole = "Lagermedarbejder";
    
    public string[] Roles { get; } = [ "Lagermedarbejder", "Chef" ];
    public ObservableCollection<MedarbejderDto> Medarbejdere { get; } = [];
    public ObservableCollection<string> Top { get; } = [];
    public ObservableCollection<string> Categories { get; } = [];

    // Styring af medarbejders adgang i systemet.
    partial void OnChosenChanged(MedarbejderDto? value)
    {
        Active = value?.IsActive ?? false;
        AccessProducts = value?.Access.Contains("Product") ?? false;
        AccessStatistics = value?.Access.Contains("Statistic") ?? false;
    }
    
    // Log ind (Use case 1)
    [RelayCommand]
    private Task LogIn() => Try(async () =>
    {
        if (await _apiClient.LogInAsync(Username, Password) != "Chef") throw new Exception("Kun adgang for admin");
        LoggedIn = true;
        await GetData();
    });
    
    // Log ud (Use case 8)
    [RelayCommand]
    private void LogOut()
    {
        _apiClient.LogOut();
        LoggedIn = false;
        Password = "";
    }
    
    // Liste over medarbjedere og statistik (Use case 9)
    [RelayCommand]
    private Task Get() => Try(GetData);

    private async Task GetData()
    {
        Medarbejdere.Clear();
        foreach (var m in await _apiClient.GetAsync<List<MedarbejderDto>>("Medarbejdere")) Medarbejdere.Add(m);
        var Statistik = await _apiClient.GetAsync<StatSvar>("api/statistik");
        Top.Clear();
        foreach (var s in Statistik.TopMedarbejdere)  Top.Add($"{s.Name}: {s.ProductPosts}");
        Categories.Clear();
        foreach (var s in Statistik.Categories)  Categories.Add($"{s.Name}: {s.ProductPosts}");
    }
    
    // Juster adgangen for medarbjedere (Use case 5 og 6)
    [RelayCommand]
    private Task Save() => Try(async () =>
    {
        if (Chosen is null) return;
        List<string> access = [];
        if (AccessProducts) access.Add("Product");
        if (AccessStatistics) access.Add("Statistic");
        await _apiClient.SendAsync(HttpMethod.Put, $"api/medarbjedere/{Chosen}",
            new OpdaterMedarbejderRequest(Active, access));
        await GetData();
    });
    
    // Opret medarbjeder (Use case 4)
    [RelayCommand]
    private Task MakeEmployee() => Try(async () =>
    {
        await _apiClient.SendAsync(HttpMethod.Post, "api/medarbejdere",
            new OpretMedarbejderRequest(NewUserName, NewPassword, NewRole));
        await GetData();
    });

    private async Task Try(Func<Task> handling)
    {
        Message = "";
        try {await  handling(); }
        catch (Exception e)
        {
            Message = e.Message;
        }
    }
    */
}