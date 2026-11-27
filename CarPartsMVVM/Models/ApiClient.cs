using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace CarPartsMVVM.Models;

public class ApiClient (string url) 
{
    private readonly HttpClient _http = new()                                                                                                                                                           
      {                                                                                                                                                                                                   
          BaseAddress = new Uri(url)                                                                                                                                                  
      };                                                                                                                                                                                                  
                                                                                                                                                                                                          
      public async Task<string> CreateTestPostAsync()                                                                                                                                                     
      {                                                                                                                                                                                                   
          var response = await _http.PostAsync("/test", null);                                                                                                                                            
          response.EnsureSuccessStatusCode();                                                                                                                                                             
          return await response.Content.ReadAsStringAsync();
      }
    /*
    private readonly HttpClient _http = new () { BaseAddress = new Uri(url)};
 
    public async Task<string> LogInAsync(string username, string password)
    {
        var answer =
            await ReadAsync<LoginResponse>(await _http.PostAsJsonAsync("api/login",
                new LoginRequest(username, password)));
        _http.DefaultRequestHeaders.Authorization = new("bearer", answer.Token);
        return answer.Role;
    }
    
    public void LogOut() => _http.DefaultRequestHeaders.Authorization = null;
    
    public async Task<T> GetAsync<T>(string sti) => await ReadAsync<T>(await _http.GetAsync(sti));

    public async Task SendAsync(HttpMethod method, string sti, object data) =>
        Check(await _http.SendAsync(new HttpRequestMessage(method, sti) { Content = JsonContent.Create(data) }));
    private static async Task<T> ReadAsync<T>(HttpResponseMessage response)
    {
        Check(response);
        return (await response.Content.ReadFromJsonAsync<T>());
    }

    private static void Check(HttpResponseMessage response)
    {
        if (!response.IsSuccessStatusCode) throw new Exception($"Fejl {(int)response.StatusCode} {response.ReasonPhrase}");
    }
*/
}