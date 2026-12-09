using System.Collections.Generic;

namespace CarPartsMVVM.UnitTests;

public interface IEmployeeRepository
{
    List<Employee> GetAll();
    
}