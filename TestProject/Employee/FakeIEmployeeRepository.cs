using System.Collections.Generic;

namespace CarPartsMVVM.UnitTests;

public class FakeIEmployeeRepository : IEmployeeRepository
{
    public List<Employee> GetAll()
    {
        return new List<Employee>
        {
            new Employee("DoeJoe", "Admin", "Standard")
        };
    }
}