using System;
using System.Collections.Generic;
using System.Text;
using Logistics.Domain.Enums;

namespace Logistics.Domain.Entities
{
    public class ShipmentItem : BaseEntity
    {
        public int ShipmentId { get; set; }

        public Shipment Shipment { get; set; } = null!;

        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitWeight { get; set; }
    }
}
