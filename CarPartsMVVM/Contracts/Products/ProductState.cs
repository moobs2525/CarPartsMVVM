using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsMVVM.Contracts.Products
{
    // Defines the available product condition states.
    public enum ProductState
    {
        Fejlfri = 0,
        Brugt = 1,
        Restureret = 2
    }
}