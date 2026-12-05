using Logistics.Application.Interfaces.Repositories;
using Logistics.Domain.Entities;
using Logistics.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Infrastructure.Repositories
{
    public class DriverRepository : IDriverRepository
    {
        private readonly ApplicationDbContext _context;

        public DriverRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddDriverAsync(Driver driver)
        {
            await _context.Drivers.AddAsync(driver);

        }

        public async Task<List<Driver>> GetAllDriversAsync()
        {
            return await _context.Drivers.ToListAsync();
        }

        public async Task<Driver?> GetByLicenseNumberAsync(string licenseNumber)
        {
            return await _context.Drivers.FirstOrDefaultAsync(d => d.LicenseNumber == licenseNumber);
        }


        public async Task<Driver?> GetDriverByIdAsync(int driverId)
        {
            return await _context.Drivers.FirstOrDefaultAsync(d => d.Id == driverId);
        }

        public async Task<Driver?> GetDriverByIdentityUserIdAsync(string identityUserId)
        {
            return await _context.Drivers.FirstOrDefaultAsync(d => d.IdentityUserId == identityUserId);
        }

        public async Task saveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
