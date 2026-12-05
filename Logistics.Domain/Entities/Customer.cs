using System;
using System.Collections.Generic;
using System.Text;
using Logistics.Domain.Enums;

namespace Logistics.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string FirstName { get; set; } = string.Empty;

        public string LastName { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string PhoneNumber { get; set; } = string.Empty;
        public string IdentityUserId { get; set; } = string.Empty;
        public ICollection<Shipment> Shipments { get; set; }
            = new List<Shipment>();
    }
}
