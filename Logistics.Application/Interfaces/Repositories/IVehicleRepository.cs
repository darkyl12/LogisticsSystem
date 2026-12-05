using Logistics.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.Interfaces.Repositories
{
    public interface  IVehicleRepository
    {
        Task<Vehicle> GetVehicleByPlateNumberAsync(string plateNumber);
        Task<Vehicle> GetVehicleByIdAsync(int id);
        Task<List<Vehicle>> GetAllVehiclesAsync();
        Task AddVehicles(Vehicle vehicle);  
        Task  SaveChangesAsync();

    }
}
