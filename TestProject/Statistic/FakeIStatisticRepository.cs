using System.Collections.Generic;


namespace CarPartsMVVM.UnitTests;

public class FakeIStatisticRepository : IStatisticRepository
{
    public List<ShowStatistic> GetAll()
    {
    
    List<ShowStatistic> stats = new List<ShowStatistic>();
        
        for (int i = 1; i <= 12; i++)
    {
            string year = "2025";
            string month = i.ToString();

            ShowStatistic statistic = new ShowStatistic(year, month);

            stats.Add(statistic);
        }

        return stats;
        
    }
}