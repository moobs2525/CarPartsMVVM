using System.Collections.Generic;
using System;

namespace CarPartsMVVM;

// DTO'er til Log in  
public record LoginRequest(string Username, string Password);
// DTO'er til Log in 
public record LoginRequest(string _Username, string _Password);
public record LoginResponse(string Token, string Role);

// DTO'er til AdminKlient
public record MedarbejderDto(string Username, string Role, bool IsActive, List<string> Access);
public record OpretMedarbejderRequest(string Username, string Password, string Role);
public record OpdaterMedarbejderRequest(bool IsActive, List<string> Access);

// DTO'er til MobilKlient
public record OpretProduktRequest(string Stelnummer, string Brand, string Model, int Year, string UsedState, decimal Price);
public record ProduktDto(string Stelnummer, string Brand, string Model, int Year, string UsedState, decimal Price);

// DTO'er tilstatistik
public record YearlyStatisticsDto(int Year, int[] PostsPerMonth);
public record StatistikPunkt(string Navn, double Vaerdi);


// -------------------------------------------------------
// DTO til modtagelse af opslag fra API'et.
// Indeholder både information om opslaget og produktet.
// -------------------------------------------------------
//----- alt under her er nyt ----------
public class PostDto
{
    // Opslagets unikke ID.
    public string? _Id { get; set; }

    // Opslagets titel eller overskrift.
    public string? _Title { get; set; }

    // Dato og tidspunkt for oprettelse af opslaget.
    public DateTime _DateTime { get; set; }

    // Produktet, som er tilknyttet opslaget.
    public ProductDto? _Product { get; set; }
}


// DTO til modtagelse af produktinformation fra API'et.

public class ProductDto
{
    public string? _VinNumber { get; set; }
    
    public string? _Name { get; set; }
    
    public decimal _Price { get; set; }
    
    public ProductState _ProductState { get; set; }
    
    public string? _Brand { get; set; }
    
    public string? _Model { get; set; }
    
    public int _Year { get; set; }
}



// Enum til beskrivelse af reservedelens stand.
// Skal matche værdierne i API'ets ProductState.
public enum ProductState
{
    Fejlfri = 0,
    Brugt = 1,
    Restureret = 2
}

// DTO til modtagelse af medarbejdere fra API'et.
// DTO til modtagelse af medarbejdere fra API'et.
public class EmployeeReadDto
{
    // Medarbejderens unikke ID.
    public string? _Id { get; set; }

    // Medarbejderens fulde navn.
    public string? _Name { get; set; }

    // Medarbejderens rolle.
    public EmployeeRoles _Role { get; set; }

    // Medarbejderens brugernavn.
    public string? _Username { get; set; }

    // Medarbejderens adgangskode.
    public string? _Password { get; set; }

    // Medarbejderens adresse.
    public AddressDto? _Address { get; set; }
}

// DTO til medarbejderens adresse.
public class AddressDto
{
    public string? _Street { get; set; }

    public string? _City { get; set; }

    public string? _PostalCode { get; set; }
}

// Roller, som matcher API'ets EmployeeRoles enum.
public enum EmployeeRoles
{
    admin = 0,
    standard = 1
}