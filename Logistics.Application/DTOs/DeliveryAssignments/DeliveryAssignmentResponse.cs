using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.DTOs.DeliveryAssignments
{
    public class DeliveryAssignmentResponse
    {
        public int Id { get; set; }

        public int ShipmentId { get; set; }
        public string TrackingNumber { get; set; }

        public int DriverId { get; set; }
        public string DriverName { get; set; }

        public int VehicleId { get; set; }
        public string PlateNumber { get; set; }

        public DateTime AssignedAt { get; set; }
        public DateTime? CompletedAt { get; set; }
    }
}
