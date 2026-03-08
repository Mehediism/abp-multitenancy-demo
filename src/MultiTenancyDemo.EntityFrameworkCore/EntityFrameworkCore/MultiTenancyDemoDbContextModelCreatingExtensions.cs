using Microsoft.EntityFrameworkCore;
using MultiTenancyDemo.Products;

namespace MultiTenancyDemo.EntityFrameworkCore
{
    public static class MultiTenancyDemoDbContextModelCreatingExtensions
    {
        public static void ConfigureMultiTenancyDemo(this ModelBuilder builder)
        {
            builder.Entity<Product>(b =>
            {
                b.ToTable("Products");
                b.ConfigureByConvention();
            });
        }
    }
}
