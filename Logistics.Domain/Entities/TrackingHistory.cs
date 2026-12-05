using System;
using System.Collections.Generic;
using System.Text;
using Logistics.Domain.Enums;

namespace Logistics.Domain.Entities
{
    public class TrackingHistory : BaseEntity
    {
        public int ShipmentId { get; set; }

        public Shipment Shipment { get; set; } = null!;

        public ShipmentStatus Status { get; set; }

        public string? Location { get; set; }

        public string? Description { get; set; }

        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;  
    }
}
