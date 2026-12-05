using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Domain.Enums
{
    public enum ShipmentStatus
    {
        Pending,
        Confirmed,
        Processing,
        ReadyForDispatch,
        Assigned,
        PickedUp,
        InTransit,
        Delivered,
        Cancelled,
        Failed
    }
}
