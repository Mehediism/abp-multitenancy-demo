using System;
using Volo.Abp.Domain.Entities;
using Volo.Abp.MultiTenancy;

namespace MultiTenancyDemo.Products
{
    /// <summary>
    /// Multi-tenant product entity. Implements IMultiTenant for automatic tenant filtering.
    /// </summary>
    public class Product : AggregateRoot<Guid>, IMultiTenant
    {
        public Guid? TenantId { get; set; }

        public string Name { get; set; } = null!;
        public float Price { get; set; }

        protected Product() { }

        public Product(Guid id, string name, float price) : base(id)
        {
            Name = name;
            Price = price;
        }
    }
}
