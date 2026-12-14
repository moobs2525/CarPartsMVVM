using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsMVVM.Contracts.Statistics
{
    // Represents yearly statistics containing the number of posts per month.
    public record YearlyStatisticsDto(int Year, int[] PostsPerMonth);
}