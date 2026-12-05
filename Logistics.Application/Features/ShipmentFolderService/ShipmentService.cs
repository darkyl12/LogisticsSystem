using Logistics.Application.DTOs.Drivers;
using Logistics.Application.DTOs.Shipments;
using Logistics.Application.Interfaces.Repositories;
using Logistics.Application.Interfaces.Services;
using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using Microsoft.AspNetCore.Http.Features;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.Features.ShipmentFolderService
{
    public class ShipmentService : IShipmentService
    {
        public readonly IShipmentRepository _shipmentRepository;
        public readonly ICustomerRepository _customerRepository;

        public readonly IDriverRepository _driverRepository;

        public ShipmentService(IShipmentRepository shipmentRepository)
        {
            _shipmentRepository = shipmentRepository;
        }

        public async Task<ShipmentResponse> CreateShipmentAsync(CreateShipmentRequest request , string IdentityUserId)
        {
            var customer = await _customerRepository.GetCustomerByIdentityUserIdAsync(IdentityUserId);
            if (customer == null) {
                throw new Exception("Customer does not exist");
            }
            decimal totalWeight = 0;
            foreach (var item in request.Items)
            {
                if (item.Quantity <= 0 || item.UnitWeight <= 0)
                {
                    throw new Exception("invalid shipment  item data");
                }


                totalWeight += item.Quantity * item.UnitWeight;

            }
            decimal deliveryCost = 50 + (totalWeight * 10);

            var shipment = new Logistics.Domain.Entities.Shipment
            {
                TrackingNumber = "SHP-" +
                    Guid.NewGuid().ToString("N")[..12],

                CustomerId = customer.Id,
                PickupAddress = request.PickupAddress,

                DeliveryAddress = request.DeliveryAddress,

                TotalWeight = totalWeight,

                DeliveryCost = deliveryCost,

                Status = ShipmentStatus.Pending,

                Items = request.Items.Select(item => new ShipmentItem
                {
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    UnitWeight = item.UnitWeight

                }).ToList()


            };

            await _shipmentRepository.AddAsync(shipment);
            await _shipmentRepository.SaveChangesAsync();

            return new ShipmentResponse
            {
                Id = shipment.Id,
                TrackingNumber = shipment.TrackingNumber,
                CustomerName = customer.FirstName + " " + customer.LastName,
                PickupAddress = shipment.PickupAddress,
                DeliveryAddress = shipment.DeliveryAddress,
                TotalWeight = shipment.TotalWeight,
                DeliveryCost = shipment.DeliveryCost,
                Status = shipment.Status,
                CreatedAt = shipment.CreatedAt
            };
            }
        private bool IsValidStatusTransition(
    ShipmentStatus currentStatus,
    ShipmentStatus newStatus)
        {
            return currentStatus switch
            {
                ShipmentStatus.Pending =>
                    newStatus == ShipmentStatus.ReadyForDispatch,

                ShipmentStatus.ReadyForDispatch =>
                    newStatus == ShipmentStatus.PickedUp,

                ShipmentStatus.PickedUp =>
                    newStatus == ShipmentStatus.InTransit,

                ShipmentStatus.InTransit =>
                    newStatus == ShipmentStatus.Delivered,

                _ => false
            };
        }

        public async Task<List<DriverShipmentResponse>> GetDriverShipmentsAsync(
      string identityUserId)
        {
            var driver = await _driverRepository
                .GetDriverByIdentityUserIdAsync(identityUserId);

            if (driver == null)
                throw new Exception("Driver profile not found.");

            var assignments = await _shipmentRepository
                .GetAssignmentsByDriverIdAsync(driver.Id);

            var result = assignments.Select(a => new DriverShipmentResponse
            {
                ShipmentId = a.Shipment.Id,
                TrackingNumber = a.Shipment.TrackingNumber,
                PickupAddress = a.Shipment.PickupAddress,
                DeliveryAddress = a.Shipment.DeliveryAddress,
                TotalWeight = a.Shipment.TotalWeight,
                DeliveryCost = a.Shipment.DeliveryCost,
                Status = a.Shipment.Status,
                AssignedAt = a.AssignedAt
            }).ToList();

            return result;
        }

        public async Task<ShipmentResponse?> GetShipmentByTrackingNumberAsync(
        string trackingNumber,
        string? identityUserId)
        {
            var shipment = await _shipmentRepository
                .GetByTrackingNumberAsync(trackingNumber);

            if (shipment == null)
                return null;

            // If identityUserId is provided, the user must own the shipment
            if (identityUserId != null &&
                shipment.Customer.IdentityUserId != identityUserId)
            {
                return null;
            }

            var shipmentResponse = new ShipmentResponse
            {
                Id = shipment.Id,
                TrackingNumber = shipment.TrackingNumber,
                CustomerName = shipment.Customer.FirstName + " " +
                               shipment.Customer.LastName,
                PickupAddress = shipment.PickupAddress,
                DeliveryAddress = shipment.DeliveryAddress,
                TotalWeight = shipment.TotalWeight,
                DeliveryCost = shipment.DeliveryCost,
                Status = shipment.Status,
                CreatedAt = shipment.CreatedAt
            };

            return shipmentResponse;
        }

        public async Task<List<TrackingHistoryResponse>?> GetTrackingHistoryAsync(
      string trackingNumber,
      string? identityUserId,
      bool isAdmin,
      bool isDriver)
        {
            var shipment = await _shipmentRepository
                .GetByTrackingNumberAsync(trackingNumber);

            if (shipment == null)
                return null;

            if (!isAdmin)
            {
                if (identityUserId == null)
                    return null;

                if (isDriver)
                {
                    var driver = await _driverRepository
                        .GetDriverByIdentityUserIdAsync(identityUserId);

                    if (driver == null)
                        return null;

                    var isAssigned = await _shipmentRepository
                        .HasDriverBeenAssignedToShipmentAsync(
                            shipment.Id,
                            driver.Id);

                    if (!isAssigned)
                        return null;
                }
                else
                {
                    if (shipment.Customer.IdentityUserId != identityUserId)
                        return null;
                }
            }

            var trackingHistory = await _shipmentRepository
                .GetTrackingHistoriesAsync(shipment.Id);

            var result = trackingHistory.Select(history =>
                new TrackingHistoryResponse
                {
                    Status = history.Status,
                    Location = history.Location,
                    Description = history.Description,
                    UpdatedAt = history.RecordedAt
                }).ToList();

            return result;
        }

        public async Task UpdateShipmentStatusAsync(
    int shipmentId,
    UpdateShipmentStatusRequest request, 
    string? identityUserID, 
    bool isAdmin)
        {
            var shipment = await _shipmentRepository.GetByIdAsync(shipmentId);

            if (shipment == null)
            {
                throw new Exception("Shipment not found.");
            }

            if (!IsValidStatusTransition(shipment.Status, request.Status))
            {
                throw new InvalidOperationException(
                    $"Cannot change shipment status from {shipment.Status} to {request.Status}.");
            }
            if (!isAdmin)
            {
                if(identityUserID==null)
                    throw new Exception("Unauthorized.");
                var driver = await _driverRepository.GetDriverByIdentityUserIdAsync(identityUserID);
                if (driver == null)
                {
                   throw new Exception("Driver profile not found.");
                }
                var isAssigned = await _shipmentRepository.IsShipmentAssignedToDriverAsync(shipmentId, driver.Id);
                if (!isAssigned)
                {
                    throw new Exception("You are not assigned to this shipment.");
                }
            }
            shipment.Status = request.Status;

            var history = new TrackingHistory
            {
                ShipmentId = shipmentId,
                Status = request.Status,
                Location = request.Location,
                Description = request.Description,
                RecordedAt = DateTime.UtcNow
            };

            await _shipmentRepository.AddTrackingHistoryAsync(history);

            await _shipmentRepository.SaveChangesAsync();
        }

        
    }
    }

