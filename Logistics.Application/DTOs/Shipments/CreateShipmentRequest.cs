using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.DTOs.Shipments
{
    public class CreateShipmentRequest
    {
  

        public string PickupAddress { get; set; } = string.Empty;

        public string DeliveryAddress { get; set; } = string.Empty;

        public List<ShipmentItemRequest> Items { get; set; }
            = new List<ShipmentItemRequest>();
    }
}
