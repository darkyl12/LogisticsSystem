using Logistics.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Domain.Entities
{
    public class Driver : BaseEntity
    {
        public string IdentityUserId { get; set; } = string.Empty;
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string LicenseNumber { get; set; } = string.Empty;

        public DateTime LicenseExpiryDate { get; set; }

        public DriverStatus Status { get; set; }
            = DriverStatus.Available;

        public ICollection<DeliveryAssignment> Assignments { get; set; }
            = new List<DeliveryAssignment>();
    }
}
