using Logistics.Application.DTOs.Vehicles;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.Interfaces.Services
{
    public interface IVehicleService
    {
        public Task<VehicleResponse> CreateVehicleAsync(CreateVehicleRequest request);
        public Task<List<VehicleResponse>> GetAllVehiclesAsync();
        public Task<VehicleResponse> GetVehicleByIdAsync(int id);

        public Task<VehicleResponse> GetVehicleByPlateNumberAsync(string plateNumber);

        

    }
}
