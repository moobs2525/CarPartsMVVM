using System.Collections.Generic;

namespace CarPartsMVVM.UnitTests;

public interface IStatisticRepository
{
    List<ShowStatistic> GetAll();
    
}