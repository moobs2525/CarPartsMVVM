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
                                                                                                                                                                                                          
      [RelayCommand]                                                                                                                                                                                      
      private async Task SendTestAsync()                                                                                                                                                                  
      {                                                                                                                                                                                                   
          try   { Status = await _api.CreateTestPostAsync(); }                                                                                                                                            
          catch (HttpRequestException ex) { Status = $"Fejl: {ex.Message}"; }                                                                                                                             
      }
    
    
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