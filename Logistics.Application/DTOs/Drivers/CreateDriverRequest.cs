using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Logistics.Application.DTOs.Drivers
{
    public class CreateDriverRequest
    {
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }
        [Required]
        public string LicenseNumber { get; set; }
        [Required]  
        public DateTime LicenseExpiryDate { get; set; }
    }
}
