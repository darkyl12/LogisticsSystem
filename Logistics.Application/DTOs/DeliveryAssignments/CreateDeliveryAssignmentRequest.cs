using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Logistics.Application.DTOs.DeliveryAssignments
{
    public class CreateDeliveryAssignmentRequest
    {
        [Required]
        [Range(1, int.MaxValue)]
        public int ShipmentId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int DriverId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int VehicleId { get; set; }
    }
}
