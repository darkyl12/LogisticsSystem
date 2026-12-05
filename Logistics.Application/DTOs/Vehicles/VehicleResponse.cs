using Logistics.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Logistics.Application.DTOs.Vehicles
{
    public class VehicleResponse
    {
       
            public int Id { get; set; } 
            public string plateNumber { get; set; }
           
            public string model { get; set; }
            
            public int manufacturerYear { get; set; }
        
            public decimal maximumLoadWeight { get; set; }
            public VehicleStatus Status { get; set; }
       
    }
}
