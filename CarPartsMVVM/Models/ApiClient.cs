using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace CarPartsMVVM.Models;

public class ApiClient(string url)
{
    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri(url)
    };

    public async Task<string> CreateTestPostAsync()
    {
        var response = await _http.PostAsync("/testPost", null);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }

    // Sender det indtastede brugernavn & kode til API'et,
    // som printer det i konsollen.
    public async Task<string> SendUsernameAsync(
        string username, string password)
    {
        var response = await _http.PostAsJsonAsync(
            "/testAvalonia", new LoginRequest(username, password));

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }


    //-----------------ny del----------------------

    // Henter alle opslag fra MongoDB gennem API'et.
    public async Task<List<PostDto>> GetPostsAsync()
    {
        // Sender en HTTP GET-request til API'et.
        var response = await _http.GetAsync("/testGetAvalonia");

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
        var response = await _http.GetAsync(
            "/testGetEmployeesAvalonia");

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
        var response = await _http.PostAsJsonAsync(
            "/testCreateEmployeeAvalonia", employee);

        // Kontrollerer, om medarbejderen er blevet oprettet.
        response.EnsureSuccessStatusCode();

        // Returnerer API'ets svar.
        return await response.Content.ReadAsStringAsync();
    }


    //------------------------------------------------------------

    // Opdaterer en eksisterende medarbejders navn
    // og eventuelt adgangskode.
    public async Task<string> UpdateEmployeeAsync(
        string id,
        string name,
        string? password)
    {
        // Opretter et objekt, som matcher UpdateEmployeeDTO
        // i vores API.
        var employee = new
        {
            _Name = name,

            // Hvis adgangskoden ikke er udfyldt, sendes null.
            // API'et beholder dermed den eksisterende adgangskode.
            _Password = string.IsNullOrWhiteSpace(password)
                ? null
                : password
        };

        // Sender en HTTP PUT-request til API'et.
        // Medarbejderens ID bruges til at identificere
        // den medarbejder, som skal opdateres.
        var response = await _http.PutAsJsonAsync(
            $"/testUpdateEmployeeAvalonia/{Uri.EscapeDataString(id)}",
            employee);

        // Kontrollerer, om opdateringen er gennemført.
        response.EnsureSuccessStatusCode();

        // Returnerer API'ets svar.
        return await response.Content.ReadAsStringAsync();
    }


    //------------------------------------------------------------

    // Sletter en eksisterende medarbejder ud fra medarbejderens ID.
    public async Task<string> DeleteEmployeeAsync(string id)
    {
        // Sender en HTTP DELETE-request til API'et.
        // ID'et identificerer den medarbejder, som skal slettes.
        var response = await _http.DeleteAsync(
            $"/testDeleteEmployeeAvalonia/{Uri.EscapeDataString(id)}");

        // Kontrollerer, om medarbejderen er blevet slettet.
        response.EnsureSuccessStatusCode();

        // Returnerer API'ets svar.
        return await response.Content.ReadAsStringAsync();
    }


    //------------------------------------------------
}