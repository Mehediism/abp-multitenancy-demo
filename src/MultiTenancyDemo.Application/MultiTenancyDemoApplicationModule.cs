using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.AutoMapper;
using Volo.Abp.Modularity;

namespace MultiTenancyDemo
{
    [DependsOn(
        typeof(MultiTenancyDemoDomainModule),
        typeof(AbpAutoMapperModule)
    )]
    public class MultiTenancyDemoApplicationModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
            Configure<AbpAutoMapperOptions>(options =>
            {
                options.AddMaps<MultiTenancyDemoApplicationModule>();
            });
        }
    }
}
