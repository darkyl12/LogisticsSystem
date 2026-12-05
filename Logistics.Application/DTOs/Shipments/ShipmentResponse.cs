using System;
using System.Collections.Generic;
using System.Text;
using Logistics.Domain.Enums;

namespace Logistics.Application.DTOs.Shipments
{
    public class ShipmentResponse
    {
        public int Id { get; set; }

        public string TrackingNumber { get; set; } = string.Empty;

        public string CustomerName { get; set; } = string.Empty;

        public string PickupAddress { get; set; } = string.Empty;

        public string DeliveryAddress { get; set; } = string.Empty;

        public decimal TotalWeight { get; set; }

        public decimal DeliveryCost { get; set; }


        public ShipmentStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
