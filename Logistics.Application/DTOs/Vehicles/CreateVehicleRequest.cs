using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Logistics.Application.DTOs.Vehicles
{
    public class CreateVehicleRequest
    {
        [Required]
        public string plateNumber { get; set; }
        [Required]
        public string model { get; set; }
        [Required]
        public int manufacturerYear { get; set; }
        [Required]
        public decimal maximumLoadWeight { get; set; }
    }
}
