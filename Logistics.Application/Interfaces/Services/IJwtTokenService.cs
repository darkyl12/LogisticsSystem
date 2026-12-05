
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.Interfaces.Services
{
    public interface IJwtTokenService
    {
        Task<string> GenerateTokenAsync(string userId);
    }
}