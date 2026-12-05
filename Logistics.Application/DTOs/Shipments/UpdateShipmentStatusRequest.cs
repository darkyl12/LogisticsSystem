using Logistics.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Logistics.Application.DTOs.Shipments
{
    public class UpdateShipmentStatusRequest
    {
        [Required]
        public ShipmentStatus Status { get; set; }

        public string? Location { get; set; }

        public string? Description { get; set; }
    }
}
