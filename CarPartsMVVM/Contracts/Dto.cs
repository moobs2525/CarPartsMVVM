using System.Collections.Generic;

namespace CarPartsMVVM;

// DTO'er til Log in  
public record LoginRequest(string Username, string Password);
public record LoginResponse(string Token, string Role);

// DTO'er til AdminKlient
public record MedarbejderDto(string Username, string Role, bool IsActive, List<string> Access);
public record OpretMedarbejderRequest(string Username, string Password, string Role);
public record OpdaterMedarbejderRequest(bool IsActive, List<string> Access);

// DTO'er til MobilKlient
public record OpretProduktRequest(string Stelnummer, string Brand, string Model, int Year, string UsedState, decimal Price);
public record ProduktDto(string Stelnummer, string Brand, string Model, int Year, string UsedState, decimal Price);

// DTO'er tilstatistik
public record StatDto(string Name, int ProductPosts );
public record StatSvar(List<StatDto> TopMedarbejdere, List<StatDto> Categories);