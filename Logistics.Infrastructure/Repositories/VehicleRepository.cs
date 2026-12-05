using System;
using System.Collections.Generic;
using System.Text;
using Logistics.Domain.Entities;
using Logistics.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using Logistics.Infrastructure.Persistence;
namespace Logistics.Infrastructure.Repositories
{
    public class VehicleRepository : IVehicleRepository
    {
        private readonly ApplicationDbContext _context;
        public VehicleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddVehicles(Vehicle vehicle)
        {
            await _context.Vehicles.AddAsync(vehicle);
        }

        public async Task<List<Vehicle>> GetAllVehiclesAsync()
        {
            return await _context.Vehicles.ToListAsync();
        }

        public async Task<Vehicle> GetVehicleByIdAsync(int id)
        {
            return await _context.Vehicles.FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task<Vehicle> GetVehicleByPlateNumberAsync(string plateNumber)
        {
            return await _context.Vehicles.FirstOrDefaultAsync(v => v.PlateNumber == plateNumber);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
      


