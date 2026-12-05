using Logistics.Application.DTOs.Drivers;
using Logistics.Application.Interfaces.Repositories;
using Logistics.Application.Interfaces.Services;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.Features.DriverFolderService
{
    public class DriverService : IDriverService
    {
        private readonly IDriverRepository _driverRepository;

        public DriverService(IDriverRepository driverRepository)
        {
            _driverRepository = driverRepository;
        }

        public async Task<DriverRespone> CreateDriverAsync(CreateDriverRequest request , string identityID)
        {

          var user  = await _driverRepository.GetByLicenseNumberAsync(request.LicenseNumber);
            if (user != null)
            {
                throw new Exception("Driver with the same license number already exists.");
            }
            if (request.LicenseExpiryDate <= DateTime.UtcNow)
            {
                throw new Exception("License expiry date must be in the future.");
            }

            var driver = new Driver
            {  
                IdentityUserId=identityID ?? string.Empty,
                FirstName = request.FirstName,
                LastName = request.LastName,
                LicenseNumber = request.LicenseNumber,
                LicenseExpiryDate = request.LicenseExpiryDate,
                CreatedAt = DateTime.UtcNow,
                Status = DriverStatus.Available
            };
            
            await _driverRepository.AddDriverAsync(driver);
            await _driverRepository.saveChangesAsync();
            return new DriverRespone
            {
                Id = driver.Id,
                FirstName = driver.FirstName,
                LastName = driver.LastName,
                LicenseNumber = driver.LicenseNumber,
                LicenseExpiryDate = driver.LicenseExpiryDate,
                CreatedAt = driver.CreatedAt,
                Status = driver.Status
            };  
        }

        public async Task<List<DriverRespone>> GetAllDriversAsync()
        {
            var drivers = await _driverRepository.GetAllDriversAsync();
            return drivers.Select(d => new DriverRespone
            {
                Id = d.Id,
                FirstName = d.FirstName,
                LastName = d.LastName,
                LicenseNumber = d.LicenseNumber,
                LicenseExpiryDate = d.LicenseExpiryDate,
                CreatedAt = d.CreatedAt,
                Status = d.Status
            }).ToList();
        }

        public async Task<DriverRespone?> GetDriverByIdAsync(int driverId)
        {
            var driver =await _driverRepository.GetDriverByIdAsync(driverId);
            if (driver == null)
            {
                return null;
            }

            return new DriverRespone
            {
                Id = driver.Id,
                FirstName = driver.FirstName,
                LastName = driver.LastName,
                LicenseNumber = driver.LicenseNumber,
                LicenseExpiryDate = driver.LicenseExpiryDate,
                CreatedAt = driver.CreatedAt,
                Status = driver.Status
            };
        }

        public async Task<DriverRespone?> GetDriverByLicenseNumberAsync(string licenseNumber)
        {
            var driver = await _driverRepository.GetByLicenseNumberAsync(licenseNumber);
            if (driver == null)
            {
                return null;
            }

            return new DriverRespone
            {
                Id = driver.Id,
                FirstName = driver.FirstName,
                LastName = driver.LastName,
                LicenseNumber = driver.LicenseNumber,
                LicenseExpiryDate = driver.LicenseExpiryDate,
                CreatedAt = driver.CreatedAt,
                Status = driver.Status
            };
        }
    }
}
