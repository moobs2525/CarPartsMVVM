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

// Implements communication with the CarParts API through HTTP requests.
public class ApiClient(string url) : IApiClient
{
    // Configures HttpClient with cookie authentication and manual redirect handling.
    private readonly HttpClient _http = new(new HttpClientHandler
    {
        CookieContainer = new CookieContainer(),
        UseCookies = true,
        AllowAutoRedirect = false
    })
    {
        BaseAddress = new Uri(url)
    };
    

    // Sends a test POST request to the API.
    public async Task<string> CreateTestPostAsync()
    {
        var response = await _http.PostAsync("/getPost", null);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }


    // ---------------- Authentication and authorization ----------------
    // Sends login credentials and receives the authentication cookie.
    public async Task<string> SendUsernameAsync(
        string username, string password)
    {
        var response = await _http.PostAsJsonAsync(
            "/login", new LoginRequest(username, password));

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }


    // Checks administrator authorization using the authentication cookie.
    public async Task<bool> CheckAdminAsync()
    {
        var response = await _http.GetAsync("/checkAdmin");

        return response.StatusCode == HttpStatusCode.OK;
    }


    // Logs out the employee through the API.
    public async Task LogoutAsync()
    {
        var response = await _http.GetAsync("/logout");

        response.EnsureSuccessStatusCode();
    }



    // Retrieves product posts from the API.
    public async Task<List<PostDto>> GetPostsAsync()
    {
        var response = await _http.GetAsync("/getPost");

        response.EnsureSuccessStatusCode();

        // Deserializes the JSON response into a list of PostDto objects.
        var posts = await response.Content
            .ReadFromJsonAsync<List<PostDto>>();

        return posts ?? new List<PostDto>();
    }

    

    // Retrieves employees from the API.
    public async Task<List<EmployeeReadDto>> GetEmployeesAsync()
    {
        var response = await _http.GetAsync("/getEmployees");

        response.EnsureSuccessStatusCode();

        // Deserializes the JSON response into a list of employee DTOs.
        var employees = await response.Content
            .ReadFromJsonAsync<List<EmployeeReadDto>>();

        return employees ?? new List<EmployeeReadDto>();
    }

    

    // Creates a new employee through an HTTP POST request.
    public async Task<string> CreateEmployeeAsync(
        string name,
        int role,
        string username,
        string password,
        string street,
        string city,
        string postalCode)
    {
        // Creates an object matching the API's EmployeeDTO structure.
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

        // Sends the employee data as JSON.
        var response = await _http.PostAsJsonAsync("/createEmployee", employee);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
    

    // Deletes an existing employee through an HTTP DELETE request.
    public async Task<string> DeleteEmployeeAsync(string id)
    {
        // Includes the employee ID in the request URL.
        var response = await _http.DeleteAsync(
            $"/deleteEmployee/{Uri.EscapeDataString(id)}");

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
    

    // Updates an existing employee through an HTTP PUT request.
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
        // Creates an object matching the API's UpdateEmployeeDTO structure.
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

        // Sends the updated employee data as JSON with the employee ID in the URL.
        var response = await _http.PutAsJsonAsync(
            $"/updateEmployee/{Uri.EscapeDataString(id)}",
            employee);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadAsStringAsync();
    }
    

    // Retrieves and deserializes yearly statistics from the API.
    public async Task<List<YearlyStatisticsDto>>
        GetStatisticsAsync()
    {
        var response = await
            _http.GetAsync("/getStatistics");

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<List
                   <YearlyStatisticsDto>>()
               ?? new List<YearlyStatisticsDto>();
    }
}