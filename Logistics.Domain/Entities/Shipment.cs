using System;
using System.Collections.Generic;
using System.Text;
using Logistics.Domain.Enums;

namespace Logistics.Domain.Entities
{
    public class Shipment : BaseEntity
    {
        public string TrackingNumber { get; set; } = string.Empty;

        public int CustomerId { get; set; }

        public Customer Customer { get; set; } = null!;

        public string PickupAddress { get; set; } = string.Empty;

        public string DeliveryAddress { get; set; } = string.Empty;

        public decimal TotalWeight { get; set; }

        public decimal DeliveryCost { get; set; }

        public ShipmentStatus Status { get; set; }
            = ShipmentStatus.Pending;

        public ICollection<ShipmentItem> Items { get; set; }
            = new List<ShipmentItem>();

        public ICollection<DeliveryAssignment> Assignments { get; set; }
            = new List<DeliveryAssignment>();

        public ICollection<TrackingHistory> TrackingHistories { get; set; }
            = new List<TrackingHistory>();
    }
}
