using System;
using System.Collections.Generic;
using System.Text;
using Logistics.Domain.Enums;

namespace Logistics.Domain.Entities
{
    public class DeliveryAssignment : BaseEntity
    {
        public int ShipmentId { get; set; }

        public Shipment Shipment { get; set; } = null!;

        public int DriverId { get; set; }

        public Driver Driver { get; set; } = null!;

        public int VehicleId { get; set; }

        public Vehicle Vehicle { get; set; } = null!;

        public DateTime AssignedAt { get; set; }

        public DateTime? CompletedAt { get; set; }
    }
}
