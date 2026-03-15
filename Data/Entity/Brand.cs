using System;
using System.Collections.Generic;
using System.Text;

namespace EFP48.Data.Entity
{
    public class Brand
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public DateTime CreatedAt { get; set; }

        // Navigation property (one brand → many products)
        public List<Product>? Products { get; set; }
    }
}
