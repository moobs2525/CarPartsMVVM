using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsMVVM.Contracts.Employess
{
    // Represents employee data retrieved from the API.
    public class EmployeeReadDto
    {
        public string? _Id { get; set; }

        public string? _Name { get; set; }

        public EmployeeRoles _Role { get; set; }

        public string? _Username { get; set; }

        public string? _Password { get; set; }

        public AddressDto? _Address { get; set; }
    }
}