using Logistics.Application.DTOs.Drivers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.Interfaces.Services
{
    public interface IDriverService
    {
        Task<DriverRespone> CreateDriverAsync(CreateDriverRequest request ,string? identityUserId=null);
        Task<List<DriverRespone>> GetAllDriversAsync();
        Task<DriverRespone?> GetDriverByIdAsync(int driverId);
        Task<DriverRespone?> GetDriverByLicenseNumberAsync(string licenseNumber);

    }
}
