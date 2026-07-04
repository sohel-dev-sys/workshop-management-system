using System;
using System.Collections.Generic;
using System.Text;
using WorkshopMS.Domain.Common;

namespace WorkshopMS.Domain.Entities
{
    public class ProductCategory : BaseEntity
    {
        public string Name { get; set; } = string.Empty;

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
