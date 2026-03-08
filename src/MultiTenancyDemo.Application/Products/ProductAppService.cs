using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Volo.Abp.Application.Services;
using Volo.Abp.Domain.Repositories;

namespace MultiTenancyDemo.Products
{
    /// <summary>
    /// Application service for products. Queries are automatically scoped to current tenant.
    /// </summary>
    public class ProductAppService : ApplicationService, IProductAppService
    {
        private readonly IRepository<Product, Guid> _productRepository;

        public ProductAppService(IRepository<Product, Guid> productRepository)
        {
            _productRepository = productRepository;
        }

        public async Task<List<ProductDto>> GetListAsync()
        {
            var list = await _productRepository.GetListAsync();
            return ObjectMapper.Map<List<Product>, List<ProductDto>>(list);
        }

        public async Task<ProductDto> CreateAsync(CreateProductDto input)
        {
            var product = new Product(GuidGenerator.Create(), input.Name, input.Price);
            await _productRepository.InsertAsync(product);
            return ObjectMapper.Map<Product, ProductDto>(product);
        }
    }
}
