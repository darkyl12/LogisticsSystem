using Logistics.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.Interfaces.Repositories
{
    public interface IDriverRepository
    {
        Task<Driver?> GetDriverByIdentityUserIdAsync(string identityUserId);
        Task<Driver?> GetDriverByIdAsync(int driverId);
        Task<List<Driver>> GetAllDriversAsync();
        Task AddDriverAsync(Driver driver);
        Task <Driver?> GetByLicenseNumberAsync(string licenseNumber);
        Task  saveChangesAsync();
       
    }
}
