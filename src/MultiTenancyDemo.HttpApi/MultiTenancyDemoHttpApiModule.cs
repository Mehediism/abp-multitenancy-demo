using Microsoft.Extensions.DependencyInjection;
using Volo.Abp.AspNetCore.Mvc;
using Volo.Abp.Modularity;

namespace MultiTenancyDemo
{
    [DependsOn(
        typeof(MultiTenancyDemoApplicationModule),
        typeof(AbpAspNetCoreMvcModule)
    )]
    public class MultiTenancyDemoHttpApiModule : AbpModule
    {
        public override void ConfigureServices(ServiceConfigurationContext context)
        {
        }
    }
}
