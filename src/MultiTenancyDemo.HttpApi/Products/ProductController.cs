using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Volo.Abp.AspNetCore.Mvc;

namespace MultiTenancyDemo.Products
{
    [Route("api/products")]
    public class ProductController : AbpController
    {
        private readonly IProductAppService _productAppService;

        public ProductController(IProductAppService productAppService)
        {
            _productAppService = productAppService;
        }

        [HttpGet]
        public async Task<IActionResult> GetListAsync()
        {
            return Ok(await _productAppService.GetListAsync());
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync([FromBody] CreateProductDto input)
        {
            return Ok(await _productAppService.CreateAsync(input));
        }
    }
}
