using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.EntityFrameworkCore;
using Volo.Abp.Modularity;

namespace MultiTenancyDemo.EntityFrameworkCore
{
    [DependsOn(
        typeof(MultiTenancyDemoDomainModule),
        typeof(AbpEntityFrameworkCoreModule)
    )]
    public class MultiTenancyDemoEntityFrameworkCoreModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            context.Services.AddAbpDbContext<MultiTenancyDemoDbContext>(options =>
            {
                options.AddDefaultRepositories(includeAllEntities: true);
            });
        }
    }
}
