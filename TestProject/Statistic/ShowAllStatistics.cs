using System.Collections.Generic;

namespace CarPartsMVVM.UnitTests;

public class ShowAllStatistics
{
    private readonly IStatisticRepository repository;
    
    public ShowAllStatistics (IStatisticRepository repository)
    {
        this.repository = repository;
    }

    public List<ShowStatistic> Execute()
    {
        return repository.GetAll();
    }
}