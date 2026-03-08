using Microsoft.EntityFrameworkCore;
using MultiTenancyDemo.Products;
using Volo.Abp.Data;
using Volo.Abp.EntityFrameworkCore;

namespace MultiTenancyDemo.EntityFrameworkCore
{
    [ConnectionStringName("Default")]
    public class MultiTenancyDemoDbContext : AbpDbContext<MultiTenancyDemoDbContext>
    {
        public DbSet<Product> Products { get; set; }

        public MultiTenancyDemoDbContext(DbContextOptions<MultiTenancyDemoDbContext> options)
            : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ConfigureMultiTenancyDemo();
        }
    }
}
