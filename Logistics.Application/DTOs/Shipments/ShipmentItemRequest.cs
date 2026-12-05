using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.DTOs.Shipments
{
    public class ShipmentItemRequest
    {
        public string ProductName { get; set; } = string.Empty;

        public int Quantity { get; set; }

        public decimal UnitWeight { get; set; }
    }
}
