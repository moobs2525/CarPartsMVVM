using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CarPartsMVVM.Contracts.Employess;
using CarPartsMVVM.Contracts.Products;
using CarPartsMVVM.Contracts.Statistics;
using CarPartsMVVM.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;


namespace CarPartsMVVM.ViewModels;

// Manages product data, employee administration and statistics.
public partial class MainPageModel : ObservableObject
{
    private readonly IApiClient _api;

    // Receives the API client through dependency injection.
    public MainPageModel(IApiClient api)
    {
        _api = api;
    }


    [ObservableProperty]
    private string _status = "";
    

    // Observable collection that automatically notifies the View of collection changes.
    public ObservableCollection<PostDto> Posts { get; } = new();


    // Retrieves product posts from the API and updates the DataGrid.
    [RelayCommand]
    public async Task LoadPostsAsync()
    {
        try
        {
            Status = "Henter produkter...";

            var posts = await _api.GetPostsAsync();

            // Clears existing data before loading the updated collection.
            Posts.Clear();

            foreach (var post in posts)
            {
                Posts.Add(post);
            }

            Status = $"{Posts.Count} produkter hentet.";
        }
        catch (Exception ex)
        {
            Status = $"Fejl ved hentning af produkter: {ex.Message}";
        }
    }


    // Sends a test post to the API.
    [RelayCommand]
    private async Task SendTestAsync()
    {
        try { Status = await _api.CreateTestPostAsync(); }
        catch (HttpRequestException ex) { Status = $"Fejl: {ex.Message}"; }
    }
    

    // Observable collection containing the employees displayed in EmployeesView.
    public ObservableCollection<EmployeeReadDto> Employees { get; }
        = new();

    [ObservableProperty]
    private string _employeeStatus = "";


    // Retrieves employees from the API and updates the collection.
    [RelayCommand]
    public async Task LoadEmployeesAsync()
    {
        try
        {
            EmployeeStatus = "Henter medarbejdere...";

            var employees = await _api.GetEmployeesAsync();

            Employees.Clear();

            foreach (var employee in employees)
            {
                Employees.Add(employee);
            }

            EmployeeStatus = $"{Employees.Count} medarbejdere hentet.";
        }
        catch (Exception ex)
        {
            EmployeeStatus = $"Fejl ved hentning af medarbejdere: {ex.Message}";
        }
    }


    // Stores the selected employee from the DataGrid.
    [ObservableProperty]
    private EmployeeReadDto? _selectedEmployee;
    

    // Stores the employee ID used for update and delete operations.
    [ObservableProperty]
    private string _employeeId = "";

    // Controls whether the administration window is in creation or editing mode.
    [ObservableProperty]
    private bool _isCreatingEmployee = true;

    [ObservableProperty]
    private bool _isEditingEmployee = false;
    

    // ObservableProperty generates public properties for data binding and change notifications.

    [ObservableProperty]
    private string _employeeName = "";

    [ObservableProperty]
    private string _employeeUsername = "";

    [ObservableProperty]
    private string _employeePassword = "";

    [ObservableProperty]
    private EmployeeRoles _employeeRole = EmployeeRoles.standard;

    // Provides available employee roles for the ComboBox.
    public EmployeeRoles[] EmployeeRoleOptions { get; }
        = Enum.GetValues<EmployeeRoles>();

    [ObservableProperty]
    private string _employeeStreet = "";

    [ObservableProperty]
    private string _employeeCity = "";

    [ObservableProperty]
    private string _employeePostalCode = "";
    

    // Creates a new employee through the API client.
    [RelayCommand]
    public async Task CreateEmployeeAsync()
    {
        try
        {
            // Validates the administration mode and required fields.
            if (!IsCreatingEmployee)
            {
                EmployeeStatus = "Vinduet anvendes ikke til oprettelse.";
                return;
            }

            if (string.IsNullOrWhiteSpace(EmployeeName) ||
                string.IsNullOrWhiteSpace(EmployeeUsername) ||
                string.IsNullOrWhiteSpace(EmployeePassword))
            {
                EmployeeStatus = "Navn, brugernavn og adgangskode skal udfyldes.";
                return;
            }

            EmployeeStatus = "Opretter medarbejder...";

            // Sends the employee information to the API.
            await _api.CreateEmployeeAsync(
                EmployeeName,
                (int)EmployeeRole,
                EmployeeUsername,
                EmployeePassword,
                EmployeeStreet,
                EmployeeCity,
                EmployeePostalCode);

            // Resets the form and refreshes the employee collection.
            ClearEmployeeFields();

            await LoadEmployeesAsync();

            EmployeeStatus = "Medarbejderen er blevet oprettet.";
        }
        catch (Exception ex)
        {
            EmployeeStatus = $"Fejl ved oprettelse: {ex.Message}";
        }
    }
    

    // Updates an existing employee through the API client.
    [RelayCommand]
    public async Task UpdateEmployeeAsync()
    {
        try
        {
            // Validates the selected employee and required fields.
            if (!IsEditingEmployee ||
                string.IsNullOrWhiteSpace(EmployeeId))
            {
                EmployeeStatus = "Ingen medarbejder valgt.";
                return;
            }

            if (string.IsNullOrWhiteSpace(EmployeeName) ||
                string.IsNullOrWhiteSpace(EmployeeUsername))
            {
                EmployeeStatus = "Navn og brugernavn skal udfyldes.";
                return;
            }

            EmployeeStatus = "Opdaterer medarbejder...";

            // Sends the updated employee information to the API.
            await _api.UpdateEmployeeAsync(
                EmployeeId,
                EmployeeName,
                (int)EmployeeRole,
                EmployeeUsername,
                EmployeePassword,
                EmployeeStreet,
                EmployeeCity,
                EmployeePostalCode);

            // Refreshes the employee collection.
            await LoadEmployeesAsync();

            EmployeeStatus = "Medarbejderen er blevet opdateret.";
        }
        catch (Exception ex)
        {
            EmployeeStatus = $"Fejl ved opdatering: {ex.Message}";
        }
    }
    

    // Deletes an existing employee through the API client.
    [RelayCommand]
    public async Task DeleteEmployeeAsync()
    {
        try
        {
            // Validates that an existing employee is selected.
            if (!IsEditingEmployee ||
                string.IsNullOrWhiteSpace(EmployeeId))
            {
                EmployeeStatus = "Ingen medarbejder valgt.";
                return;
            }

            EmployeeStatus = "Sletter medarbejder...";

            // Sends the employee ID to the API.
            await _api.DeleteEmployeeAsync(EmployeeId);

            // Resets the form, clears the selection and refreshes the collection.
            ClearEmployeeFields();

            SelectedEmployee = null;

            await LoadEmployeesAsync();

            EmployeeStatus = "Medarbejderen er blevet slettet.";
        }
        catch (Exception ex)
        {
            EmployeeStatus = $"Fejl ved sletning: {ex.Message}";
        }
    }
    

    // Clears employee input fields and resets the administration mode.
    public void ClearEmployeeFields()
    {
        EmployeeName = "";
        EmployeeUsername = "";
        EmployeePassword = "";
        EmployeeStreet = "";
        EmployeeCity = "";
        EmployeePostalCode = "";

        EmployeeRole = EmployeeRoles.standard;

        EmployeeId = "";

        IsCreatingEmployee = true;
        IsEditingEmployee = false;
    }


    // Populates the form with data from the selected employee.
    public bool LoadSelectedEmployeeFields()
    {
        // Ensures that an employee has been selected.
        if (SelectedEmployee == null)
        {
            EmployeeStatus = "Du skal først vælge en medarbejder.";
            return false;
        }

        // Transfers employee information to the form properties.
        EmployeeId = SelectedEmployee._Id ?? "";

        EmployeeName = SelectedEmployee._Name ?? "";
        EmployeeUsername = SelectedEmployee._Username ?? "";

        EmployeePassword = SelectedEmployee._Password ?? "";

        EmployeeStreet = SelectedEmployee._Address?._Street ?? "";
        EmployeeCity = SelectedEmployee._Address?._City ?? "";
        EmployeePostalCode = SelectedEmployee._Address?._PostalCode ?? "";

        EmployeeRole = SelectedEmployee._Role;

        // Switches the administration window to editing mode.
        IsCreatingEmployee = false;
        IsEditingEmployee = true;

        EmployeeStatus = "";

        return true;
    }


    // ---------------- Statistics ----------------
    // Observable collections containing yearly statistics and chart data.
    public ObservableCollection<YearlyStatisticsDto>
          StatisticsYears
    { get; } = new();

    public ObservableCollection<StatisticsPoint> StatisticsPoints { get; } = new();

    [ObservableProperty]
    private YearlyStatisticsDto? _selectedYear;


    // Retrieves statistics from the API and selects the latest year by default.
    [RelayCommand]
    public async Task LoadStatisticsAsync()
    {
        try
        {
            var stats = await _api.GetStatisticsAsync();

            StatisticsYears.Clear();

            foreach (var s in stats.OrderBy(s => s.Year))
                StatisticsYears.Add(s);

            SelectedYear = StatisticsYears.LastOrDefault();
        }
        catch (Exception ex)
        {
            Status = $"Fejl ved hentning af statistik: {ex.Message}";
        }
    }


    // Updates the chart when the selected year changes.
    partial void OnSelectedYearChanged(YearlyStatisticsDto? value)
    {
        StatisticsPoints.Clear();

        if (value is null) return;

        // Uses Danish month names and a fixed chart scale.
        var danish = CultureInfo.GetCultureInfo("da-DK");

        double max = 25;

        // Converts monthly post counts into chart data points.
        for (int i = 0; i < value.PostsPerMonth.Length; i++)
        {
            string month = danish.DateTimeFormat.GetAbbreviatedMonthName(i + 1);
            double height = value.PostsPerMonth[i] / max * 100;

            StatisticsPoints.Add(new StatisticsPoint(month, height));
        }
    }
}