using Logistics.Application.DTOs.Drivers;
using Logistics.Application.DTOs.Shipments;
using Logistics.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;
namespace Logistics.Application.Interfaces.Services
{
    public interface IShipmentService
    {
        Task<ShipmentResponse> CreateShipmentAsync(
              CreateShipmentRequest request , string IdentityUserID);

        Task<ShipmentResponse?> GetShipmentByTrackingNumberAsync(
            string trackingNumber,string? identityUserID);

        Task<List<DriverShipmentResponse>> GetDriverShipmentsAsync(
        string identityUserId);
        Task UpdateShipmentStatusAsync(int shipmentId, UpdateShipmentStatusRequest request,String?identityUserID,bool isAdmin);

        Task<List<TrackingHistoryResponse>> GetTrackingHistoryAsync(
     string trackingNumber,
     string? identityUserId,
     bool isAdmin,
     bool isDriver);
    }
}
