using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsMVVM.Contracts.Products
{
    public class PostDto
    {
        // Opslagets unikke ID.
        public string? _Id { get; set; }

        // Opslagets titel eller overskrift.
        public string? _Title { get; set; }

        // Dato og tidspunkt for oprettelse af opslaget.
        public DateTime _DateTime { get; set; }

        // Produktet, som er tilknyttet opslaget.
        public ProductDto? _Product { get; set; }
    }
}
