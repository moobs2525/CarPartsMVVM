using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsMVVM.Contracts.Statistics
{
    public record YearlyStatisticsDto(int Year, int[] PostsPerMonth);
}
