using Logistics.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.DTOs.Drivers
{
    public class DriverRespone
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string LicenseNumber { get; set; } = string.Empty;
        public DateTime LicenseExpiryDate { get; set; }

        public DateTime CreatedAt { get; set; }
        public DriverStatus Status { get; set; } 
    }
}
