using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsMVVM.Contracts.Employess
{
    // Represents employee address data transferred between the API and the client.
    public class AddressDto
    {
        public string? _Street { get; set; }

        public string? _City { get; set; }

        public string? _PostalCode { get; set; }
    }
}