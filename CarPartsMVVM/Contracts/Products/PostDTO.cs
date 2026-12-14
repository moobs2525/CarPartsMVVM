using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsMVVM.Contracts.Products
{
    // Represents post data transferred between the API and the client,
    // including the associated product.
    public class PostDto
    {
        public string? _Id { get; set; }

        public string? _Title { get; set; }

        public DateTime _DateTime { get; set; }

        public ProductDto? _Product { get; set; }
    }
}