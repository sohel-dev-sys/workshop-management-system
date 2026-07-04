using System;
using System.Collections.Generic;
using System.Text;
using WorkshopMS.Domain.Common;

namespace WorkshopMS.Domain.Entities
{
    public class Vehicle : BaseEntity
    {
        public string VehicleNumber { get; set; } = string.Empty;
        public string VehicleType { get; set; } = string.Empty;
        public string Company { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public string? Color { get; set; }
        public string? EngineNumber { get; set; }
        public string? ChassisNumber { get; set; }

        // Foreign key
        public int CustomerId { get; set; }

        // Navigation property: the customer this vehicle belongs to
        public Customer Customer { get; set; } = null!;
    }
}
