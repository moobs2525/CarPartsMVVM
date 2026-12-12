using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsMVVM.Contracts.Employess
{
    public class EmployeeReadDto
    {
        // Medarbejderens unikke ID.
        public string? _Id { get; set; }

        // Medarbejderens fulde navn.
        public string? _Name { get; set; }

        // Medarbejderens rolle.
        public EmployeeRoles _Role { get; set; }

        // Medarbejderens brugernavn.
        public string? _Username { get; set; }

        // Medarbejderens adgangskode.
        public string? _Password { get; set; }

        // Medarbejderens adresse.
        public AddressDto? _Address { get; set; }
    }
}
