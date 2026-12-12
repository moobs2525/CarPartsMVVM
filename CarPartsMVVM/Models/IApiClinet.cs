using CarPartsMVVM.Contracts.Employess;
using CarPartsMVVM.Contracts.Products;
using CarPartsMVVM.Contracts.Statistics;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CarPartsMVVM.Models;

public interface IApiClient
{
    // Login / logout
    Task<string> SendUsernameAsync(string username, string password);
    Task<bool> CheckAdminAsync();
    Task LogoutAsync();

    // Posts / products
    Task<string> CreateTestPostAsync();
    Task<List<PostDto>> GetPostsAsync();

    // Employees
    Task<List<EmployeeReadDto>> GetEmployeesAsync();

    Task<string> CreateEmployeeAsync(
        string name, int role, string username, string password,
        string street, string city, string postalCode);

    Task<string> UpdateEmployeeAsync(
        string id, string name, int role, string username, string password,
        string street, string city, string postalCode);

    Task<string> DeleteEmployeeAsync(string id);

    // Statistics
    Task<List<YearlyStatisticsDto>> GetStatisticsAsync();
}