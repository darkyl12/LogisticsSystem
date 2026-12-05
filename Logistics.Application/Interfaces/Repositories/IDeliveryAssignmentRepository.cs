using Logistics.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.Interfaces.Repositories
{
    public interface IDeliveryAssignmentRepository
    {
        Task<DeliveryAssignment?> GetByIdAsync(int id);
        Task<DeliveryAssignment?> GetActiveByDriverIdAsync(int driverId);
        Task<DeliveryAssignment?> GetActiveByVehicleIdAsync(int vehicleId);

        Task<DeliveryAssignment?> GetActiveByShipmentIdAsync(int shipmentId);

        Task AddAsync(DeliveryAssignment deliveryAssignment);

        Task SaveChangesAsync();
    }
}
