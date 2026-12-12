using System;
using System.Collections.Generic;
using System.Text;

namespace CarPartsMVVM.Contracts.Auth
{
    public record LoginRequest(string _Username, string _Password);
}
