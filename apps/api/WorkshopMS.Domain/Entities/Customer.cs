using System;
using System.Collections.Generic;
using System.Text;
using WorkshopMS.Domain.Common;

namespace WorkshopMS.Domain.Entities
{
    public class Customer : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string? GSTNumber { get; set; }

        // Navigation property: one customer can have many vehicles
        public ICollection<Vehicle> Vehicles { get; set; } = new List<Vehicle>();
    }
}
