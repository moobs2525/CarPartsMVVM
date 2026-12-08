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
          var response = await _http.PostAsync("/testPost", null);                                                                                                                                            
          response.EnsureSuccessStatusCode();                                                                                                                                                             
          return await response.Content.ReadAsStringAsync();
      }

      // Sender det indtastede brugernavn & kode til API'et, som printer det i konsollen 
      public async Task<string> SendUsernameAsync(string username, string password)
      {
          var response = await _http.PostAsJsonAsync("/testAvalonia", new LoginRequest(username, password));
          response.EnsureSuccessStatusCode();
          return await response.Content.ReadAsStringAsync();
      }
      
      //-------------------------------------------------------
      // Henter alle opslag fra MongoDB gennem API'et.
      public async Task<string> GetPostsAsync()
      {
          // Sender en HTTP GET-request til API'et.
          var response = await _http.GetAsync("/getPosts");

          // Kontrollerer, om API'et returnerer en successtatus.
          response.EnsureSuccessStatusCode();

          // Returnerer de modtagne opslag som JSON.
          return await response.Content.ReadAsStringAsync();
      }

}
