using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsMVVM.Contracts.Products
{
    public class ProductDto
    {
        public string? _VinNumber { get; set; }

        public string? _Name { get; set; }

        public decimal _Price { get; set; }

        public ProductState _ProductState { get; set; }

        public string? _Brand { get; set; }

        public string? _Model { get; set; }

        public int _Year { get; set; }
    }
}
