using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsMVVM.Contracts.Statistics
{
    // Represents a data point used in the statistics chart.
    public record StatisticsPoint(string Navn, double Vaerdi);
}