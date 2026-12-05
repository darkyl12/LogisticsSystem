using System;
using System.Collections.Generic;
using System.Text;
using Logistics.Domain.Entities;
namespace Logistics.Application.Interfaces.Repositories
{
    public interface IShipmentRepository
    {
        Task AddAsync(Shipment shipment);

        Task<Shipment?> GetByIdAsync(int id);

        Task<Shipment?> GetByTrackingNumberAsync(string trackingNumber);
        Task<List<DeliveryAssignment>> GetAssignmentsByDriverIdAsync(int driverId);
        Task<bool> IsShipmentAssignedToDriverAsync(
         int shipmentId,
        int driverId);

        Task SaveChangesAsync();
        Task<bool> HasDriverBeenAssignedToShipmentAsync(int shipmentId, int driverId);
        Task AddTrackingHistoryAsync(TrackingHistory history);

        Task<List<TrackingHistory>> GetTrackingHistoriesAsync(int shipmentId);
    }
}
