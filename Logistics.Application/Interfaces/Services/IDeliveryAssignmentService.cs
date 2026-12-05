using Logistics.Application.DTOs.DeliveryAssignments;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.Interfaces.Services
{
    public interface IDeliveryAssignmentService
    {
        Task<DeliveryAssignmentResponse> CreateDeliveryAssignmentAsync(CreateDeliveryAssignmentRequest request);
        Task<DeliveryAssignmentResponse> GetDeliveryAssignmentByIdAsync(int id);
        Task UpdateToPickupAsync(int ShipmentId);
        Task UpdateToInTransitAsync(int ShipmentId);
        Task CompleteDeliveryAsync(int ShipmentId);

    }
}
