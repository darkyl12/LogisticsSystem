using Logistics.Application.DTOs.DeliveryAssignments;
using Logistics.Application.Interfaces.Repositories;
using Logistics.Application.Interfaces.Services;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.Features.DeliveryFolderService
{
    public class DeliveryAssignmentService : IDeliveryAssignmentService
    {
        private readonly IDeliveryAssignmentRepository _assignmentRepository;
        private readonly IShipmentRepository _shipmentRepository;
        private readonly IDriverRepository _driverRepository;
        private readonly IVehicleRepository _vehicleRepository;

        public DeliveryAssignmentService(IDeliveryAssignmentRepository assignmentRepository, IShipmentRepository shipmentRepository, IDriverRepository driverRepository, IVehicleRepository vehicleRepository)
        {
            _assignmentRepository = assignmentRepository;
            _shipmentRepository = shipmentRepository;
            _driverRepository = driverRepository;
            _vehicleRepository = vehicleRepository;
        }

     

        public async Task<DeliveryAssignmentResponse> CreateDeliveryAssignmentAsync(CreateDeliveryAssignmentRequest request)
        {
            var shipment = await _shipmentRepository.GetByIdAsync(request.ShipmentId);
            if (shipment == null)
            {
                throw new Exception($"Shipment with ID {request.ShipmentId} not found.");
            }
            if (shipment.Status != ShipmentStatus.ReadyForDispatch)
            {
                throw new Exception($"Shipment with ID {request.ShipmentId} is not ready for dispatch.");
            }
            var driver = await _driverRepository.GetDriverByIdAsync(request.DriverId);
            if (driver.LicenseExpiryDate.Date <= DateTime.UtcNow.Date)
            {
                throw new Exception("Driver license has expired.");
            }
            if (driver == null)
            {
                throw new Exception($"Driver with ID {request.DriverId} not found.");
            }
            if (driver.Status != DriverStatus.Available)
            {
                throw new Exception($"Driver with ID {request.DriverId} is not available.");
            }
            var vehicle = await _vehicleRepository.GetVehicleByIdAsync(request.VehicleId);
            if (vehicle == null)
            {
                throw new Exception($"Vehicle with ID {request.VehicleId} not found.");
            }
            if (vehicle.Status != VehicleStatus.Available)
            {
                throw new Exception($"Vehicle with ID {request.VehicleId} is not available.");
            }
            if (vehicle.MaxLoadWeight < shipment.TotalWeight)
            {
                throw new Exception("Vehicle capacity is insufficient.");
            }

          var driverActiveAssignment = await _assignmentRepository.GetActiveByDriverIdAsync(request.DriverId);
            if (driverActiveAssignment != null)
            {
                throw new Exception($"Driver with ID {request.DriverId} already has an active assignment.");
            }
            var vehicleActiveAssignment = await _assignmentRepository.GetActiveByVehicleIdAsync(request.VehicleId);
            if (vehicleActiveAssignment != null)
            {
                throw new Exception($"Vehicle with ID {request.VehicleId} already has an active assignment.");
            }
            var shipmentActiveAssignment = await _assignmentRepository.GetActiveByShipmentIdAsync(request.ShipmentId);
            if (shipmentActiveAssignment != null)
            {
                throw new Exception($"Shipment with ID {request.ShipmentId} already has an active assignment.");
            }
            // 5. Create assignment
            var assignment = new DeliveryAssignment
            {
                ShipmentId = shipment.Id,
                DriverId = driver.Id,
                VehicleId = vehicle.Id,
                AssignedAt = DateTime.UtcNow
            };
            driver.Status = DriverStatus.OnDelivery;
            vehicle.Status = VehicleStatus.Assigned;
            shipment.Status = ShipmentStatus.Assigned;

            await _assignmentRepository.AddAsync(assignment);
            await _assignmentRepository.SaveChangesAsync();
            return new DeliveryAssignmentResponse
            {
                Id = assignment.Id,
                ShipmentId = shipment.Id,
                TrackingNumber = shipment.TrackingNumber,
                DriverId = driver.Id,
                DriverName = driver.FirstName + " " + driver.LastName,
                VehicleId = vehicle.Id,
                PlateNumber = vehicle.PlateNumber,
                AssignedAt = assignment.AssignedAt,
                CompletedAt = assignment.CompletedAt
            };
        }

        public async Task<DeliveryAssignmentResponse> GetDeliveryAssignmentByIdAsync(int id)
        {
            var assignment = await _assignmentRepository.GetByIdAsync(id);
            if (assignment == null)
            {
                throw new Exception($"Delivery assignment with ID {id} not found.");
            }
            return new DeliveryAssignmentResponse
            {
                Id = assignment.Id,
                ShipmentId = assignment.ShipmentId,
                TrackingNumber = assignment.Shipment.TrackingNumber,
                DriverId = assignment.DriverId,
                DriverName = assignment.Driver.FirstName + " " + assignment.Driver.LastName,
                VehicleId = assignment.VehicleId,
                PlateNumber = assignment.Vehicle.PlateNumber,
                AssignedAt = assignment.AssignedAt,
                CompletedAt = assignment.CompletedAt
            };
        }

        public async Task UpdateToInTransitAsync(int ShipmentId)
        {
            var shipment = await _shipmentRepository.GetByIdAsync(ShipmentId);

            if (shipment == null)
                throw new Exception("Shipment not found.");

            if (shipment.Status != ShipmentStatus.PickedUp)
                throw new Exception("Shipment must be PickedUp before transit.");

            var assignment =
                await _assignmentRepository.GetActiveByShipmentIdAsync(ShipmentId);

            if (assignment == null)
                throw new Exception("Active assignment not found.");

            shipment.Status = ShipmentStatus.InTransit;

            await _shipmentRepository.AddTrackingHistoryAsync(new TrackingHistory
            {
                ShipmentId = ShipmentId,
                Status = ShipmentStatus.InTransit,
                Description = "Shipment is now in transit.",
                RecordedAt = DateTime.UtcNow
            });

            await _assignmentRepository.SaveChangesAsync();
        }

        public async Task UpdateToPickupAsync(int ShipmentId)
        {
            var shipment = await _shipmentRepository.GetByIdAsync(ShipmentId);
            if (shipment == null)
            {
                throw new Exception($"Shipment with ID {ShipmentId} not found.");
            }
            if (shipment.Status != ShipmentStatus.Assigned)
            {
                throw new Exception($"Shipment with ID {ShipmentId} is not in an assigned state.");
            }
            var assignment = await _assignmentRepository.GetActiveByShipmentIdAsync(ShipmentId);
            if (assignment == null)
            {
                throw new Exception($"Delivery assignment for shipment with ID {ShipmentId} not found.");
            }
            shipment.Status = ShipmentStatus.PickedUp;
            await _shipmentRepository.AddTrackingHistoryAsync(new TrackingHistory
            {
                ShipmentId = shipment.Id,
                Status = ShipmentStatus.PickedUp,
                Location = shipment.DeliveryAddress
            });
            await _assignmentRepository.SaveChangesAsync();
        }
        public async Task CompleteDeliveryAsync(int shipmentId)
        {
            var shipment = await _shipmentRepository.GetByIdAsync(shipmentId);

            if (shipment == null)
                throw new Exception("Shipment not found.");

            if (shipment.Status != ShipmentStatus.InTransit)
                throw new Exception("Shipment must be InTransit before completion.");

            var assignment =
                await _assignmentRepository.GetActiveByShipmentIdAsync(shipmentId);

            if (assignment == null)
                throw new Exception("Active assignment not found.");

            var driver = await _driverRepository.GetDriverByIdAsync(assignment.DriverId);

            if (driver == null)
                throw new Exception("Driver not found.");

            var vehicle = await _vehicleRepository.GetVehicleByIdAsync(assignment.VehicleId);

            if (vehicle == null)
                throw new Exception("Vehicle not found.");

            // Update shipment
            shipment.Status = ShipmentStatus.Delivered;

            // Complete assignment
            assignment.CompletedAt = DateTime.UtcNow;

            // Release driver and vehicle
            driver.Status = DriverStatus.Available;
            vehicle.Status = VehicleStatus.Available;

            // Add tracking history
            await _shipmentRepository.AddTrackingHistoryAsync(new TrackingHistory
            {
                ShipmentId = shipmentId,
                Status = ShipmentStatus.Delivered,
                Description = "Shipment successfully delivered.",
                RecordedAt = DateTime.UtcNow
            });

            // Save everything together
            await _assignmentRepository.SaveChangesAsync();
        }
    }
}
