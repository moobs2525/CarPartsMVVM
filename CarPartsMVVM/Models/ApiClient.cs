using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Net;
using CarPartsMVVM.Contracts.Auth;
using CarPartsMVVM.Contracts.Products;
using CarPartsMVVM.Contracts.Employess;
using CarPartsMVVM.Contracts.Statistics;

namespace CarPartsMVVM.Models;

public class ApiClient(string url) : IApiClient
{
    // HttpClient anvendes til kommunikation med vores API.
    private readonly HttpClient _http = new(new HttpClientHandler
    {
        // Gemmer cookies, som modtages fra API'et.
        CookieContainer = new CookieContainer(),

        // Sørger for, at cookies automatisk sendes
        // med efterfølgende requests til API'et.
        UseCookies = true,

        // Forhindrer automatisk viderestilling,
        // så vi kan kontrollere API'ets HTTP-statuskoder.
        AllowAutoRedirect = false
    })
    {
        BaseAddress = new Uri(url)
    };

    public async Task<string> CreateTestPostAsync()
    {
        var response = await _http.PostAsync("/testPost", null);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }


    // Sender medarbejderens loginoplysninger til API'et.
    // Ved korrekt login modtager vores HttpClient
    // en authentication-cookie.
    public async Task<string> SendUsernameAsync(
        string username, string password)
    {
        // Sender brugernavn og adgangskode som JSON.
        var response = await _http.PostAsJsonAsync(
            "/Login", new LoginRequest(username, password));

        // Kaster en exception, hvis login mislykkes.
        response.EnsureSuccessStatusCode();

        // Returnerer API'ets svar.
        return await response.Content.ReadAsStringAsync();
    }
    
    // Kontrollerer, om den medarbejder, der er logget ind,
    // har administratorrettigheder.
    public async Task<bool> CheckAdminAsync()
    {
        // Sender en GET-request til API'et.
        // Authentication-cookien medsendes automatisk.
        var response = await _http.GetAsync("/checkAdmin");
        
        // Returnerer true, hvis API'et godkender
        // medarbejderens administratorrettigheder.
        return response.StatusCode == HttpStatusCode.OK;
    }
    
    // Logger medarbejderen ud gennem API'et.
    public async Task LogoutAsync()
    {
        // API'et afslutter brugerens authentication-session
        // ved at fjerne authentication-cookien hos klienten.
        var response = await _http.GetAsync("/logout");

        // Kontrollerer, om logout lykkedes.
        response.EnsureSuccessStatusCode();
    }

    //-----------------ny del----------------------

    // Henter alle opslag fra MongoDB gennem API'et.
    public async Task<List<PostDto>> GetPostsAsync()
    {
        // Sender en HTTP GET-request til API'et.
        var response = await _http.GetAsync("/testGet");

        // Kontrollerer, om API'et returnerer en successtatus.
        response.EnsureSuccessStatusCode();

        // Konverterer det modtagne JSON til en liste af PostDto.
        var posts = await response.Content
            .ReadFromJsonAsync<List<PostDto>>();

        // Returnerer opslagene.
        // Hvis API'et returnerer null, returneres en tom liste.
        return posts ?? new List<PostDto>();
    }


    //----------------------------------------------------- nyt her under ------

    // Henter alle medarbejdere fra API'et.
    public async Task<List<EmployeeReadDto>> GetEmployeesAsync()
    {
        // Sender en HTTP GET-request til vores endpoint.
        var response = await _http.GetAsync("/getEmployees");

        // Kaster en exception, hvis API'et returnerer en fejl.
        response.EnsureSuccessStatusCode();

        // Deserialiserer JSON-svaret til en liste af medarbejdere.
        var employees = await response.Content
            .ReadFromJsonAsync<List<EmployeeReadDto>>();

        // Returnerer en tom liste, hvis svaret er null.
        return employees ?? new List<EmployeeReadDto>();
    }


    //------------------------ny kode------------------------


    // Opretter en ny medarbejder gennem API'et.
    public async Task<string> CreateEmployeeAsync(
        string name,
        int role,
        string username,
        string password,
        string street,
        string city,
        string postalCode)
    {
        // Opretter et objekt med medarbejderens oplysninger.
        // Strukturen matcher EmployeeDTO i vores API.
        var employee = new
        {
            _Name = name,
            _Role = role,

            _Credentials = new
            {
                _Username = username,
                _Password = password
            },

            _Address = new
            {
                _Street = street,
                _City = city,
                _PostalCode = postalCode
            }
        };

        // Sender medarbejderens oplysninger som JSON
        // gennem en HTTP POST-request.
        var response = await _http.PostAsJsonAsync("/createEmployee", employee);;

        // Kontrollerer, om medarbejderen er blevet oprettet.
        response.EnsureSuccessStatusCode();

        // Returnerer API'ets svar.
        return await response.Content.ReadAsStringAsync();
    }
    
    //---------------- Slet medarbejder ----------------

// Sletter en eksisterende medarbejder gennem API'et.
    public async Task<string> DeleteEmployeeAsync(string id)
    {
        // Sender en HTTP DELETE-request til API'et.
        // Medarbejderens ID medsendes i URL'en.
        var response = await _http.DeleteAsync(
            $"/deleteEmployee/{Uri.EscapeDataString(id)}");

        // Kontrollerer, om medarbejderen blev slettet.
        response.EnsureSuccessStatusCode();

        // Returnerer API'ets svar.
        return await response.Content.ReadAsStringAsync();
    }
    //---------------- Opdater medarbejder ----------------

// Opdaterer en eksisterende medarbejder gennem API'et.
    public async Task<string> UpdateEmployeeAsync(
        string id,
        string name,
        int role,
        string username,
        string password,
        string street,
        string city,
        string postalCode)
    {
        // Opretter et objekt med medarbejderens oplysninger.
        // Strukturen matcher UpdateEmployeeDTO i vores API.
        var employee = new
        {
            _Name = name,
            _Role = role,
            _Username = username,
            _Password = password,

            _Address = new
            {
                _Street = street,
                _City = city,
                _PostalCode = postalCode
            }
        };

        // Sender medarbejderens oplysninger som JSON
        // gennem en HTTP PUT-request.
        // Medarbejderens ID medsendes i URL'en.
        var response = await _http.PutAsJsonAsync(
            $"/updateEmployee/{Uri.EscapeDataString(id)}",
            employee);

        // Kontrollerer, om medarbejderen er blevet opdateret.
        response.EnsureSuccessStatusCode();

        // Returnerer API'ets svar.
        return await response.Content.ReadAsStringAsync();
    }
    
    // Hent statistik fra MongoDB
    public async Task<List<YearlyStatisticsDto>>            
        GetStatisticsAsync()                                    
    {                                                       
        var response = await                                
            _http.GetAsync("/testGetStats");                        
        response.EnsureSuccessStatusCode();                 
        return await response.Content.ReadFromJsonAsync<List
                   <YearlyStatisticsDto>>()                                
               ?? new List<YearlyStatisticsDto>();          
    } 
}