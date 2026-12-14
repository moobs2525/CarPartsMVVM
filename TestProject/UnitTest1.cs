using System.Collections.Generic;

namespace CarPartsMVVM.UnitTests;

// Contains unit tests for employee access and statistics.
public class Tests
{
    // Verifies that the first employee has standard access.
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
    
    
    // Verifies that the statistics contain 12 entries for one year.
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