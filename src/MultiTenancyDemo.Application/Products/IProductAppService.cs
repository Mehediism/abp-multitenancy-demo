using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;

namespace MultiTenancyDemo.Products
{
    public interface IProductAppService : IApplicationService
    {
        Task<List<ProductDto>> GetListAsync();
        Task<ProductDto> CreateAsync(CreateProductDto input);
    }
}
