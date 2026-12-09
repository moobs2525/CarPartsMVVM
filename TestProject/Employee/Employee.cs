namespace CarPartsMVVM.UnitTests;

public class Employee
{
    public string Username { get; }
    public string Role { get; }
    public string Acces { get; }

    public Employee(string username, string role, string access)
    {
        Username = username;
        Role = role;
        Acces = access;
    }
}

