using Logistics.Domain.Entities;
using Logistics.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.DTOs.Shipments
{
    public class TrackingHistoryResponse
    {
        public int ShipmentId { get; set; }

        public ShipmentStatus Status { get; set; }

        public string? Location { get; set; }

        public string? Description { get; set; }

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
