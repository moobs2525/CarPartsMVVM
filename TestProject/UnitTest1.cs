using System.Collections.Generic;

namespace CarPartsMVVM.UnitTests;


public class Tests
{
    // Tjek rollen passer med adgang
    [Test]
    public void TestRoleHasAccess()
    {
        // Arrange
        IEmployeeRepository repository = new FakeIEmployeeRepository();
        ShowAllEmployees useCase = new ShowAllEmployees(repository);
        
        // Act
        List<Employee> res = useCase.Execute();
        
        // Assert
        Assert.That(res[0].Acces, Is.EqualTo("Standard"));
    }
    
    
    // Test statistik - Vises alt data fra et år i statitstikken?
    [Test]
    public void ShowAllMonthsInOneYear()
    {
        // Arrange
        IStatisticRepository repository = new FakeIStatisticRepository();
        ShowAllStatistics useCase = new ShowAllStatistics(repository);

        // Act
        List<ShowStatistic> res2 = useCase.Execute();

        // Assert
        Assert.That(res2.Count, Is.EqualTo(12));
    }
    
    
}