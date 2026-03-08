using System;

namespace MultiTenancyDemo.Products
{
    public class ProductDto
    {
        public Guid Id { get; set; }
        public Guid? TenantId { get; set; }
        public string Name { get; set; } = null!;
        public float Price { get; set; }
    }

    public class CreateProductDto
    {
        public string Name { get; set; } = null!;
        public float Price { get; set; }
    }
}
