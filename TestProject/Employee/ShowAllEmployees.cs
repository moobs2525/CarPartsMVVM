using System.Collections.Generic;

namespace CarPartsMVVM.UnitTests;

public class ShowAllEmployees
{
    private readonly IEmployeeRepository repository;
    
    public ShowAllEmployees (IEmployeeRepository repository)
    {
        this.repository = repository;
    }

    public List<Employee> Execute()
    {
        return repository.GetAll();
    }
}