using Logistics.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.DTOs.Drivers
{
    public class DriverShipmentResponse
    {
        public int ShipmentId { get; set; }
        public string TrackingNumber { get; set; } = string.Empty;
        public string PickupAddress { get; set; } = string.Empty;
        public string DeliveryAddress { get; set; } = string.Empty;
        public decimal TotalWeight { get; set; }
        public decimal DeliveryCost { get; set; }
        public ShipmentStatus Status { get; set; }
        public DateTime AssignedAt { get; set; }
    }
}
