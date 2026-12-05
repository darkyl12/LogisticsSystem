using System;
using System.Collections.Generic;
using System.Text;
using Logistics.Domain.Enums;

namespace Logistics.Domain.Entities
{
    public class Vehicle : BaseEntity
    {
        public string PlateNumber { get; set; } = string.Empty;

        public string Model { get; set; } = string.Empty;

        public int ManufacturingYear { get; set; }

        public decimal MaxLoadWeight { get; set; }

        public VehicleStatus Status { get; set; }
            = VehicleStatus.Available;

        public ICollection<DeliveryAssignment> Assignments { get; set; }
            = new List<DeliveryAssignment>();
    }
}
