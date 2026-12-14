using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsMVVM.Contracts.Auth
{
    // Represents login credentials sent to the API for authentication.
    public record LoginRequest(string _Username, string _Password);
}