using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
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
      //-------------------------------------------------------

// Indeholder den medarbejder, som er valgt i DataGrid.
[ObservableProperty]
private EmployeeReadDto? _selectedEmployee;

//---------------- Administration af medarbejdere ----------------

// Indeholder ID på den medarbejder, som administreres.
// ID'et bruges senere til opdatering og sletning.
[ObservableProperty]
private string _employeeId = "";

// Bestemmer, om vinduet anvendes til oprettelse.
[ObservableProperty]
private bool _isCreatingEmployee = true;

// Bestemmer, om vinduet anvendes til administration
// af en eksisterende medarbejder.
[ObservableProperty]
private bool _isEditingEmployee = false;






//------------------------------------------------------------
// Properties til oprettelse af medarbejdere.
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
//---------------- Opret medarbejder ----------------

// Opretter en ny medarbejder gennem ApiClient.
    [RelayCommand]
    public async Task CreateEmployeeAsync()
    {
        try
        {
            // Kontrollerer, at vinduet anvendes til oprettelse.
            if (!IsCreatingEmployee)
            {
                EmployeeStatus = "Vinduet anvendes ikke til oprettelse.";
                return;
            }

            // Kontrollerer, at de nødvendige felter er udfyldt.
            if (string.IsNullOrWhiteSpace(EmployeeName) ||
                string.IsNullOrWhiteSpace(EmployeeUsername) ||
                string.IsNullOrWhiteSpace(EmployeePassword))
            {
                EmployeeStatus = "Navn, brugernavn og adgangskode skal udfyldes.";
                return;
            }

            EmployeeStatus = "Opretter medarbejder...";

            // Sender medarbejderens oplysninger til API'et.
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

            // Viser en statusbesked til administratoren.
            EmployeeStatus = "Medarbejderen er blevet oprettet.";
        }
        catch (Exception ex)
        {
            // Viser en fejlbesked, hvis oprettelsen mislykkes.
            EmployeeStatus = $"Fejl ved oprettelse: {ex.Message}";
        }
    }
//---------------- Opdater medarbejder ----------------

// Opdaterer en eksisterende medarbejder gennem ApiClient.
    [RelayCommand]
    public async Task UpdateEmployeeAsync()
    {
        try
        {
            // Kontrollerer, at vi administrerer en eksisterende medarbejder.
            if (!IsEditingEmployee ||
                string.IsNullOrWhiteSpace(EmployeeId))
            {
                EmployeeStatus = "Ingen medarbejder valgt.";
                return;
            }

            // Kontrollerer, at de nødvendige felter er udfyldt.
            if (string.IsNullOrWhiteSpace(EmployeeName) ||
                string.IsNullOrWhiteSpace(EmployeeUsername))
            {
                EmployeeStatus = "Navn og brugernavn skal udfyldes.";
                return;
            }

            EmployeeStatus = "Opdaterer medarbejder...";

            // Sender medarbejderens opdaterede oplysninger til API'et.
            await _api.UpdateEmployeeAsync(
                EmployeeId,
                EmployeeName,
                (int)EmployeeRole,
                EmployeeUsername,
                EmployeePassword,
                EmployeeStreet,
                EmployeeCity,
                EmployeePostalCode);

            // Henter medarbejderne igen, så DataGrid opdateres.
            await LoadEmployeesAsync();

            // Viser en statusbesked til administratoren.
            EmployeeStatus = "Medarbejderen er blevet opdateret.";
        }
        catch (Exception ex)
        {
            // Viser en fejlbesked, hvis opdateringen mislykkes.
            EmployeeStatus = $"Fejl ved opdatering: {ex.Message}";
        }
    }
    
    //---------------- Slet medarbejder ----------------

// Sletter en eksisterende medarbejder gennem ApiClient.
    [RelayCommand]
    public async Task DeleteEmployeeAsync()
    {
        try
        {
            // Kontrollerer, at vi administrerer en eksisterende medarbejder.
            if (!IsEditingEmployee ||
                string.IsNullOrWhiteSpace(EmployeeId))
            {
                EmployeeStatus = "Ingen medarbejder valgt.";
                return;
            }

            EmployeeStatus = "Sletter medarbejder...";

            // Sender medarbejderens unikke ID til API'et.
            await _api.DeleteEmployeeAsync(EmployeeId);

            // Nulstiller indtastningsfelterne.
            ClearEmployeeFields();

            // Fjerner den valgte medarbejder.
            SelectedEmployee = null;

            // Henter medarbejderne igen, så DataGrid opdateres.
            await LoadEmployeesAsync();

            // Viser en statusbesked til administratoren.
            EmployeeStatus = "Medarbejderen er blevet slettet.";
        }
        catch (Exception ex)
        {
            // Viser en fejlbesked, hvis sletningen mislykkes.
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

        //---------------- Ny kode ----------------

        // Fjerner ID på den tidligere valgte medarbejder.
        EmployeeId = "";

        // Nulstiller vinduet til oprettelse.
        IsCreatingEmployee = true;
        IsEditingEmployee = false;
    }

// Overfører oplysninger fra den valgte medarbejder
// i DataGrid til vores indtastningsfelter.
// Overfører oplysninger fra den valgte medarbejder
// i DataGrid til vores indtastningsfelter.
    public bool LoadSelectedEmployeeFields()
    {
        // Kontrollerer, om en medarbejder er valgt.
        if (SelectedEmployee == null)
        {
            EmployeeStatus = "Du skal først vælge en medarbejder.";
            return false;
        }

        // Gemmer medarbejderens unikke ID.
        EmployeeId = SelectedEmployee._Id ?? "";

        // Overfører medarbejderens oplysninger.
        EmployeeName = SelectedEmployee._Name ?? "";
        EmployeeUsername = SelectedEmployee._Username ?? "";

        // Overfører medarbejderens eksisterende adgangskode.
        EmployeePassword = SelectedEmployee._Password ?? "";

        // Overfører medarbejderens adresseoplysninger.
        EmployeeStreet = SelectedEmployee._Address?._Street ?? "";
        EmployeeCity = SelectedEmployee._Address?._City ?? "";
        EmployeePostalCode = SelectedEmployee._Address?._PostalCode ?? "";

        // Overfører medarbejderens rolle.
        EmployeeRole = SelectedEmployee._Role;

        // Vinduet anvendes nu til en eksisterende medarbejder.
        IsCreatingEmployee = false;
        IsEditingEmployee = true;

        // Nulstiller statusbeskeden.
        EmployeeStatus = "";

        return true;
    }

//-----------------------------------------------
    
    // Hent statistikker og vis
    
    public ObservableCollection<YearlyStatisticsDto>            
        StatistikAar { get; } = new();                              
    public ObservableCollection<StatistikPunkt> StatistikPunkter{ get; } = new();                                           
                                                              
    [ObservableProperty]                                        
    private YearlyStatisticsDto? _valgtAar;                     
                                                              
    [RelayCommand]                                              
    public async Task LoadStatisticsAsync()                     
    {                                                           
        try                                                     
        {                                                       
            var stats = await _api.GetStatisticsAsync();        
            StatistikAar.Clear();                               
            foreach (var s in stats.OrderBy(s => s.Year))       
                StatistikAar.Add(s);                            
                                                              
            ValgtAar = StatistikAar.LastOrDefault(); // nyeste som standard
        }                                                       
        catch (Exception ex)                                    
        {                                                       
            Status = $"Fejl ved hentning af statistik: {ex.Message}";
        }
    }

    // Kaldes, når man skifter år i combobox 
    partial void OnValgtAarChanged(YearlyStatisticsDto? value)
    {
        StatistikPunkter.Clear();
        if (value is null) return;

        var dansk = CultureInfo.GetCultureInfo("da-DK"); // Henter det danske kalender system. i dette tilfælde månederne.
        
        double max = 25; // Højest 25 som værdi på en måned

        for (int i = 0; i < value.PostsPerMonth.Length; i++)
        {
            string maaned = dansk.DateTimeFormat.GetAbbreviatedMonthName(i + 1); // Henter måendernes navne
            double hoejde = value.PostsPerMonth[i] / max * 100; //Regner søjle højde ud

            StatistikPunkter.Add(new StatistikPunkt(maaned, hoejde));
        }
    }

    
}