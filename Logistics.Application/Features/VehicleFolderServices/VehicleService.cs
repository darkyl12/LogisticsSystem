using Logistics.Application.DTOs.Vehicles;
using Logistics.Application.Interfaces.Repositories;
using Logistics.Application.Interfaces.Services;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.Features.VehicleFolderServices
{
    public class VehicleService : IVehicleService
    {
       private readonly IVehicleRepository _vehicleRepository;
        public VehicleService(IVehicleRepository vehicleRepository)
        {
            _vehicleRepository = vehicleRepository;
        }
        public async Task<VehicleResponse> CreateVehicleAsync(CreateVehicleRequest request)
        {
            var existingVehicle = await _vehicleRepository.GetVehicleByPlateNumberAsync(request.plateNumber);
            if (existingVehicle != null)
            {
                throw new InvalidOperationException("Vehicle with the same plate number already exists.");
            }
          if(request.manufacturerYear > DateTime.UtcNow.Year)
            {
                throw new InvalidOperationException("Manufacturer year cannot be in the future.");
            }

         var vehicle = new Vehicle
            {
             PlateNumber = request.plateNumber,
             Model = request.model,
             ManufacturingYear = request.manufacturerYear,
             MaxLoadWeight = request.maximumLoadWeight,
             Status = VehicleStatus.Available
         };
            await _vehicleRepository.AddVehicles(vehicle);
            await _vehicleRepository.SaveChangesAsync();
            return new VehicleResponse
            {
                Id = vehicle.Id,
                plateNumber = vehicle.PlateNumber,
                model = vehicle.Model,
                manufacturerYear = vehicle.ManufacturingYear,
                maximumLoadWeight = vehicle.MaxLoadWeight,
                Status = vehicle.Status
            };
        }

        public async Task<List<VehicleResponse>> GetAllVehiclesAsync()
        {
            var vehicles = await _vehicleRepository.GetAllVehiclesAsync();
            return vehicles.ConvertAll(v => new VehicleResponse
            {
                Id = v.Id,
                plateNumber = v.PlateNumber,
                model = v.Model,
                manufacturerYear = v.ManufacturingYear,
                maximumLoadWeight = v.MaxLoadWeight,
                Status = v.Status
            }); 
        }

        public async Task<VehicleResponse> GetVehicleByIdAsync(int id)
        {
            var vehicle = await _vehicleRepository.GetVehicleByIdAsync(id);
            if (vehicle == null)
            {
                throw new InvalidOperationException("Vehicle not found.");
            }
            return new VehicleResponse
            {
                Id = vehicle.Id,
                plateNumber = vehicle.PlateNumber,
                model = vehicle.Model,
                manufacturerYear = vehicle.ManufacturingYear,
                maximumLoadWeight = vehicle.MaxLoadWeight,
                Status = vehicle.Status
            }                     ;
        }

        public async Task<VehicleResponse> GetVehicleByPlateNumberAsync(string plateNumber)
        {
            var vehicle =await  _vehicleRepository.GetVehicleByPlateNumberAsync(plateNumber);
            if (vehicle == null)
            {
                throw new InvalidOperationException("Vehicle not found.");
            }
            return new VehicleResponse
            {
                Id = vehicle.Id,
                plateNumber = vehicle.PlateNumber,
                model = vehicle.Model,
                manufacturerYear = vehicle.ManufacturingYear,
                maximumLoadWeight = vehicle.MaxLoadWeight,
                Status = vehicle.Status
            };
        }
    }
}
