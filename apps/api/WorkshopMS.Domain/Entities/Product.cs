using System;
using System.Collections.Generic;
using System.Text;
using WorkshopMS.Domain.Common;

namespace WorkshopMS.Domain.Entities
{
    public class Product : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public decimal PurchasePrice { get; set; }
        public decimal SellingPrice { get; set; }
        public int StockQuantity { get; set; }
        public int MinimumStock { get; set; }
        public string? Barcode { get; set; }

        // Foreign key
        public int CategoryId { get; set; }
        public ProductCategory Category { get; set; } = null!;
    }
}
